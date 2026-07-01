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
    public async Task<IActionResult> Create(CreateCommentViewModel vm, string? returnUrl)
    {
        if (!ModelState.IsValid)
            return RedirectBack(returnUrl);

        var userId = GetCurrentUserId();
        var dto = mapper.Map<CreateCommentDto>(vm);

        try
        {
            await commentService.CreateCommentAsync(userId, dto);
        }
        catch (ValidationException ex)
        {
            TempData["Error"] = ex.Errors.FirstOrDefault()?.ErrorMessage ?? "Error de validación.";
            return RedirectBack(returnUrl);
        }

        return RedirectBack(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, string content, string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(content) || content.Length > 500)
            return RedirectBack(returnUrl);

        var userId = GetCurrentUserId();
        var dto = new UpdateCommentDto { Id = id, Content = content.Trim() };

        try
        {
            await commentService.UpdateCommentAsync(userId, id, dto);
        }
        catch (ValidationException ex)
        {
            TempData["Error"] = ex.Errors.FirstOrDefault()?.ErrorMessage ?? "Error de validación.";
            return RedirectBack(returnUrl);
        }

        return RedirectBack(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, string? returnUrl)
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

        return RedirectBack(returnUrl);
    }

    private IActionResult RedirectBack(string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        var referer = Request.Headers["Referer"].ToString();
        if (!string.IsNullOrEmpty(referer) && Url.IsLocalUrl(referer))
            return Redirect(referer);
        return RedirectToAction("Index", "Home");
    }
}
