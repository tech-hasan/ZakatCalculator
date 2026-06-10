using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ZakatCalculator.Models;
using ZakatCalculator.Services;

namespace ZakatCalculator.Controllers;

/// <summary>
/// Handles the calculator pages. Controllers should stay "thin": they receive
/// the request, ask a service to do the real work, and pick a view. The actual
/// Zakat math lives in <see cref="IZakatCalculatorService"/>.
/// </summary>
public class ZakatController : Controller
{
    private readonly IZakatCalculatorService _zakatService;

    // CONSTRUCTOR INJECTION: ASP.NET Core automatically passes in the service
    // we registered in Program.cs. We never write "new ZakatCalculatorService()".
    public ZakatController(IZakatCalculatorService zakatService)
    {
        _zakatService = zakatService;
    }

    // GET: /  or  /Zakat/Index
    // Shows the empty form ready for input.
    [HttpGet]
    public IActionResult Index()
    {
        // Pass a fresh model so default values (e.g. unit = Gram,
        // standard = Silver) are pre-selected on the form.
        return View(new ZakatCalculatorModel());
    }

    // POST: /Zakat/Calculate
    // Receives the submitted form, validates it, and shows the result.
    [HttpPost]
    [ValidateAntiForgeryToken] // Protects against cross-site request forgery (CSRF).
    public IActionResult Calculate(ZakatCalculatorModel model)
    {
        // SERVER-SIDE VALIDATION: even though the browser checks the form,
        // we ALWAYS re-check on the server because the browser can be bypassed.
        if (!ModelState.IsValid)
        {
            // Re-show the form with the user's values and the error messages.
            return View("Index", model);
        }

        // Hand the validated input to the service and get the result back.
        ZakatResultViewModel result = _zakatService.Calculate(model);

        return View("Result", result);
    }

    // GET: /Zakat/Error
    // A friendly fallback page used in production when something goes wrong.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}