using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PrimeVideo.Data;
using PrimeVideo.Models;

namespace PrimeVideo.Controllers;

public class HomeController : Controller
{
    private readonly PrimeVideoContext _context;

    public HomeController(PrimeVideoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            ViewBag.ContentCount = await _context.Contents.CountAsync();
            ViewBag.DatabaseConnected = true;
        }
        catch (NpgsqlException)
        {
            ViewBag.DatabaseConnected = false;
        }

        return View();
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
