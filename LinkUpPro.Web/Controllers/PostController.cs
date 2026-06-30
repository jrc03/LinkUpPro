using System.Security.Claims;
using AutoMapper;
using FluentValidation;
using LinkUpPro.Application.DTOs.Post;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Post;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers;

[Authorize]
public class PostController(
    IPostService postService,
    INotificationService notificationService,
    IMapper mapper) : Controller
{
    private string GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var userId = GetCurrentUserId();
        ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);
        return View(new CreatePostViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePostViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(GetCurrentUserId());
            return View(vm);
        }

        var userId = GetCurrentUserId();
        var dto = mapper.Map<CreatePostDto>(vm);

        try
        {
            using var stream = vm.MediaFile?.OpenReadStream();

            await postService.CreatePostAsync(userId, dto, stream, vm.MediaFile?.FileName);

            TempData["Success"] = "La publicación fue creada correctamente.";
            return RedirectToAction("Index", "Home");
        }
        catch (ValidationException ex)
        {
            foreach (var error in ex.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);
            return View(vm);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var userId = GetCurrentUserId();

        try
        {
            var postDto = await postService.GetPostByIdAsync(id, userId);

            if (postDto.UserId != userId)
            {
                TempData["Error"] = "No posee permisos para editar esta publicación.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);

            var vm = new EditPostViewModel
            {
                Id = postDto.Id,
                Content = postDto.Content,
                ContentType = postDto.ContentType,
                Privacy = postDto.Privacy.ToString(),
                AllowComments = postDto.AllowComments,
                YouTubeUrl = postDto.ContentType == "YouTubeVideo"
                    ? postDto.MediaUrl
                    : null,
                ExistingMediaUrl = postDto.ContentType == "Image"
                    ? postDto.MediaUrl
                    : null
            };

            return View(vm);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Home");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, EditPostViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(GetCurrentUserId());
            return View(vm);
        }

        var userId = GetCurrentUserId();
        var dto = mapper.Map<UpdatePostDto>(vm);

        try
        {
            using var stream = vm.MediaFile?.OpenReadStream();

            await postService.UpdatePostAsync(userId, id, dto, stream, vm.MediaFile?.FileName);

            TempData["Success"] = "La publicación fue actualizada correctamente.";
            return RedirectToAction("Index", "Home");
        }
        catch (ValidationException ex)
        {
            foreach (var error in ex.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);
            return View(vm);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();

        try
        {
            var postDto = await postService.GetPostByIdAsync(id, userId);

            if (postDto.UserId != userId)
            {
                TempData["Error"] = "No posee permisos para eliminar esta publicación.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);

            return View(new EditPostViewModel { Id = id });
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Home");
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var userId = GetCurrentUserId();

        await postService.DeletePostAsync(userId, id);

        TempData["Success"] = "La publicación fue eliminada correctamente.";
        return RedirectToAction("Index", "Home");
    }
}
