using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

[AllowAnonymous]
[Route("Error")]
public class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;
    public ErrorController(ILogger<ErrorController> logger) => _logger = logger;

    [Route("{statusCode:int}")]
    public IActionResult HandleStatusCode(int statusCode)
    {
        ViewBag.StatusCode = statusCode;
        ViewBag.Message = statusCode switch
        {
            401 => "You need to log in to access this page.",
            403 => "You do not have permission to access this resource.",
            404 => "The page or record you're looking for could not be found.",
            _ => "Something went wrong while processing your request."
        };
        return View("Error");
    }

    [Route("500")]
    public IActionResult HandleException()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        // Technical details are logged only - never shown to the end user (SRS section 14/16).
        _logger.LogError(feature?.Error, "Unhandled exception at path {Path}", feature?.Path);

        ViewBag.StatusCode = 500;
        ViewBag.Message = "An unexpected error occurred. Our team has been notified. Please try again shortly.";
        return View("Error");
    }
}
