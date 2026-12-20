using System.Diagnostics;
using HistoryCatalog.Data;
using HistoryCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HistoryCatalog.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(new HomeViewModel
        {
            InstitutionCount = await _context.Institutions.CountAsync(),
            CollectionCount = await _context.Collections.CountAsync(),
            ExhibitCount = await _context.Exhibits.CountAsync()
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
