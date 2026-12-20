using HistoryCatalog.Data;
using HistoryCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HistoryCatalog.Controllers;

public class ExhibitsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExhibitsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Exhibits.AsNoTracking().Include(x => x.Collection).Include(x => x.Category).Include(x => x.HistoricalPeriod).OrderBy(x => x.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _context.Exhibits.AsNoTracking().Include(x => x.Collection).Include(x => x.Category).Include(x => x.HistoricalPeriod).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public async Task<IActionResult> Create()
    {
        await LoadChoicesAsync();
        return View(new Exhibit());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,CollectionId,CategoryId,HistoricalPeriodId")] Exhibit item)
    {
        await ValidateRelationsAsync(item);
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
        await LoadChoicesAsync(item);
        return View(item);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.Exhibits.FindAsync(id);
        if (item == null) return NotFound();
        await LoadChoicesAsync(item);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, [Bind("Id,Name,Description,CollectionId,CategoryId,HistoricalPeriodId")] Exhibit item)
    {
        if (id != item.Id) return BadRequest();
        if (!await _context.Exhibits.AnyAsync(x => x.Id == id)) return NotFound();
        await ValidateRelationsAsync(item);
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
                if (!await _context.Exhibits.AnyAsync(x => x.Id == id)) return NotFound();
                ModelState.AddModelError("", "Записът е променен. Презаредете страницата и опитайте отново.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Промените не могат да бъдат запазени. Проверете свързаните данни и опитайте отново.");
            }
        }
        await LoadChoicesAsync(item);
        return View(item);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Exhibits.AsNoTracking().Include(x => x.Collection).Include(x => x.Category).Include(x => x.HistoricalPeriod).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
    {
        var item = await _context.Exhibits.Include(x => x.Collection).Include(x => x.Category).Include(x => x.HistoricalPeriod).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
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

    private async Task LoadChoicesAsync(Exhibit? item = null)
    {
        ViewBag.CollectionId = new SelectList(await _context.Collections.AsNoTracking().OrderBy(x => x.Name).ToListAsync(), "Id", "Name", item?.CollectionId);
        ViewBag.CategoryId = new SelectList(await _context.Categories.AsNoTracking().OrderBy(x => x.Name).ToListAsync(), "Id", "Name", item?.CategoryId);
        ViewBag.HistoricalPeriodId = new SelectList(await _context.HistoricalPeriods.AsNoTracking().OrderBy(x => x.Name).ToListAsync(), "Id", "Name", item?.HistoricalPeriodId);
    }

    private async Task ValidateRelationsAsync(Exhibit item)
    {
        if (!await _context.Collections.AnyAsync(x => x.Id == item.CollectionId))
            ModelState.AddModelError(nameof(item.CollectionId), "Изберете съществуващ запис: колекция.");
        if (!await _context.Categories.AnyAsync(x => x.Id == item.CategoryId))
            ModelState.AddModelError(nameof(item.CategoryId), "Изберете съществуващ запис: категория.");
        if (!await _context.HistoricalPeriods.AnyAsync(x => x.Id == item.HistoricalPeriodId))
            ModelState.AddModelError(nameof(item.HistoricalPeriodId), "Изберете съществуващ запис: исторически период.");
    }
}
