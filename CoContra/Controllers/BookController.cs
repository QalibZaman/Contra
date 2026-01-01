using Microsoft.AspNetCore.Mvc;

namespace CoContra.Controllers;

public class BookController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}