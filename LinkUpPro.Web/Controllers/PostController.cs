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
    IMapper mapper) : Controller
{
    private string GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new CreatePostViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePostViewModel vm)
    {
        if (!ModelState.IsValid)
        {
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

            return View(vm);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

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

            return View(vm);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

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

        try
        {
            await postService.DeletePostAsync(userId, id);

            TempData["Success"] = "La publicación fue eliminada correctamente.";
            return RedirectToAction("Index", "Home");
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Home");
        }
    }
}
