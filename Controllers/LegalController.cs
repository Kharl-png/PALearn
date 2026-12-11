using Microsoft.AspNetCore.Mvc;

namespace PALearn.Controllers;

public class LegalController : Controller
{
    public IActionResult Terms() => View();
    public IActionResult Privacy() => View();
}