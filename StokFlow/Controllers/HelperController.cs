using Microsoft.AspNetCore.Mvc;

namespace StokFlow.Controllers;

public class HelperController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
