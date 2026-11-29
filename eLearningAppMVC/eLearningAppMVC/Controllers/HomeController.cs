using System.Diagnostics;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Home";
        return View();
    }

    public IActionResult Privacy() => View();

    public IActionResult StatusCode(int code)
    {
        Response.StatusCode = code;

        return code switch
        {
            StatusCodes.Status404NotFound => View("NotFound"),
            StatusCodes.Status403Forbidden => View("~/Views/Account/AccessDenied.cshtml"),
            _ => View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier })
        };
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
