using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Newsletter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Controllers;

/// <summary>Accepts public newsletter subscriptions.</summary>
[AllowAnonymous]
public sealed class NewsletterController : Controller
{
    private readonly ISubscriberService _subscriberService;

    /// <summary>Initializes the newsletter controller.</summary>
    /// <param name="subscriberService">The service that stores subscriber records.</param>
    public NewsletterController(ISubscriberService subscriberService) => _subscriberService = subscriberService;

    /// <summary>Validates and stores a newsletter subscription.</summary>
    /// <param name="model">The submitted subscriber email.</param>
    /// <param name="returnUrl">An optional local page to return to after submission.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>A local redirect with a user-visible result message.</returns>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(SubscribeViewModel model, string? returnUrl, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["NewsletterMessage"] = "Enter a valid email address to subscribe.";
            return RedirectToLocal(returnUrl);
        }

        var added = await _subscriberService.SubscribeAsync(model.Email, cancellationToken);
        TempData["NewsletterMessage"] = added
            ? "Thank you for subscribing!"
            : "This email is already subscribed.";
        return RedirectToLocal(returnUrl);
    }

    private IActionResult RedirectToLocal(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home");
}
