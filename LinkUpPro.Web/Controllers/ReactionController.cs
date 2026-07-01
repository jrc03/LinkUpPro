using System.Security.Claims;
using AutoMapper;
using FluentValidation;
using LinkUpPro.Application.DTOs.Reaction;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Reaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers;

[Authorize]
public class ReactionController(
    IReactionService reactionService,
    IMapper mapper) : Controller
{
    private string GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Set(ReactionViewModel vm, string? returnUrl)
    {
        if (!ModelState.IsValid)
            return RedirectBack(returnUrl);

        var userId = GetCurrentUserId();
        var dto = mapper.Map<CreateReactionDto>(vm);

        try
        {
            await reactionService.SetReactionAsync(userId, dto);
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
    public async Task<IActionResult> Remove(Guid postId, string? returnUrl)
    {
        var userId = GetCurrentUserId();

        try
        {
            await reactionService.RemoveReactionAsync(userId, postId);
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
