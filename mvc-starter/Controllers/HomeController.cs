using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using initals.Models;

namespace initals.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
