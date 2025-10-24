using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebsite.Data;
using MyWebsite.Models;
using System.Diagnostics;

namespace MyWebsite.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly MyWebsiteContext _context;


public HomeController(MyWebsiteContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var person = await _context.People.FirstOrDefaultAsync();
        return View(person);
    }

    public async Task<IActionResult> About()
    {
        var person = await _context.People.FirstOrDefaultAsync();
        return View(person);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}

