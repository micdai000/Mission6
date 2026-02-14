using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission6.Models;

namespace Mission6.Controllers;

public class HomeController : Controller
{
    private MoviesContext _context;
    
    public HomeController(MoviesContext temp) // Constructor
    {
        _context = temp;
    }
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult KnowJoel()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Movies()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Movies(Movies response)
    {
        _context.Movies.Add(response); // Add Record to the Database
        _context.SaveChanges();
        return View("Confirmations", response);
    }
}