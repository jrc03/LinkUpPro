using System.Security.Claims;
using AutoMapper;
using FluentValidation;
using LinkUpPro.Application.DTOs.Comment;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Comment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers;

[Authorize]
public class CommentController(
    ICommentService commentService,
    IMapper mapper) : Controller
{
    private string GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCommentViewModel vm)
    {
        if (!ModelState.IsValid)
            return RedirectToAction("Index", "Home");

        var userId = GetCurrentUserId();
        var dto = mapper.Map<CreateCommentDto>(vm);

        try
        {
            await commentService.CreateCommentAsync(userId, dto);
        }
        catch (ValidationException ex)
        {
            TempData["Error"] = ex.Errors.FirstOrDefault()?.ErrorMessage ?? "Error de validación.";
            return RedirectToAction("Index", "Home");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, string content)
    {
        if (string.IsNullOrWhiteSpace(content) || content.Length > 500)
            return RedirectToAction("Index", "Home");

        var userId = GetCurrentUserId();
        var dto = new UpdateCommentDto { Id = id, Content = content.Trim() };

        try
        {
            await commentService.UpdateCommentAsync(userId, id, dto);
        }
        catch (ValidationException ex)
        {
            TempData["Error"] = ex.Errors.FirstOrDefault()?.ErrorMessage ?? "Error de validación.";
            return RedirectToAction("Index", "Home");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();

        try
        {
            await commentService.DeleteCommentAsync(userId, id);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index", "Home");
    }
}
