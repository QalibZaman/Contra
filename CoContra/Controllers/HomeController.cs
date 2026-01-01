using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CoContra.Models;

namespace CoContra.Controllers;

public class HomeController(ContraDbContext dbContext) : Controller
{
    public IActionResult Index()
    {
        var authors = dbContext.Authors;
        return View(authors);
    }
    [HttpPost]
    public IActionResult Index(Author author)
    {
        if (!ModelState.IsValid) return View();
        dbContext.Authors.Add(author);
        dbContext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}