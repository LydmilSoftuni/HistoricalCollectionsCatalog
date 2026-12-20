using HistoryCatalog.Data;
using HistoryCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HistoryCatalog.Controllers;

public class InstitutionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public InstitutionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Institutions.AsNoTracking().Include(x => x.Collections).OrderBy(x => x.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _context.Institutions.AsNoTracking().Include(x => x.Collections).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        return View(new Institution());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Type")] Institution item)
    {
        if (ModelState.IsValid)
        {
            _context.Add(item);
            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Записът е добавен успешно.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Записът не може да бъде запазен. Проверете свързаните данни и опитайте отново.");
            }
        }
        return View(item);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.Institutions.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, [Bind("Id,Name,Description,Type")] Institution item)
    {
        if (id != item.Id) return BadRequest();
        if (!await _context.Institutions.AnyAsync(x => x.Id == id)) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(item);
            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Промените са запазени успешно.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Institutions.AnyAsync(x => x.Id == id)) return NotFound();
                ModelState.AddModelError("", "Записът е променен. Презаредете страницата и опитайте отново.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Промените не могат да бъдат запазени. Проверете свързаните данни и опитайте отново.");
            }
        }
        return View(item);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Institutions.AsNoTracking().Include(x => x.Collections).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
    {
        var item = await _context.Institutions.Include(x => x.Collections).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        // Проверяваме зависимите записи, без каскадно изтриване.
        if (await _context.Collections.AnyAsync(x => x.InstitutionId == id))
        {
            ModelState.AddModelError("", "Записът има свързани колекции и не може да бъде изтрит. Първо ги преместете или изтрийте.");
            return View("Delete", item);
        }
        _context.Remove(item);
        try
        {
            await _context.SaveChangesAsync();
            TempData["Success"] = "Записът е изтрит успешно.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            // Външните ключове защитават и при едновременно добавяне на зависим запис.
            ModelState.AddModelError("", "Изтриването не е извършено. Записът може да се използва от други данни.");
            return View("Delete", item);
        }
    }

}
