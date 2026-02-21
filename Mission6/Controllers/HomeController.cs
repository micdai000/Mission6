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
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Movies(Movies response)
    {
        _context.Movies.Add(response); // Add Record to the Database
        _context.SaveChanges();
        return View("Confirmations", response);
    }

    public IActionResult MovieList()
    {
        var movies = _context.Movies
            .OrderBy(x => x.Title)
            .ToList();

        return View(movies);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movieToEdit = _context.Movies
            .Single(x => x.MovieID == id);
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
        
        return View("Movies", movieToEdit);
    }

    [HttpPost]
    public IActionResult Edit(Movies updatedInfo)
    {
        _context.Update(updatedInfo);
        _context.SaveChanges();
        
        return RedirectToAction("MovieList");
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var MovieToDelete = _context.Movies
            .Single(x => x.MovieID == id);
        return  View(MovieToDelete);
    }
    
    [HttpPost]

    public IActionResult Delete(Movies movieToDelete)
    {
        _context.Movies.Remove(movieToDelete);
        _context.SaveChanges();
        return RedirectToAction("movieList");
    }
}