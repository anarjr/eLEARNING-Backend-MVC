using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Controllers;

[AllowAnonymous]
public sealed class NewsletterController : Controller
{
    private readonly ISubscriberService _newsletterService;

    public NewsletterController(ISubscriberService newsletterService)
    {
        _newsletterService = newsletterService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(NewsletterVM request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { success = false, message = "Enter a valid email address to subscribe." });
        }

        var subscribed = await _newsletterService.SubscribeAsync(request.Email, cancellationToken);
        return Json(new
        {
            success = subscribed,
            message = subscribed ? "Thank you for subscribing!" : "This email is already subscribed."
        });
    }
}
