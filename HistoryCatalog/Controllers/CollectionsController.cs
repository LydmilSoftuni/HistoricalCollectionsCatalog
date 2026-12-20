using HistoryCatalog.Data;
using HistoryCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HistoryCatalog.Controllers;

public class CollectionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CollectionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Collections.AsNoTracking().Include(x => x.Institution).Include(x => x.Exhibits).OrderBy(x => x.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _context.Collections.AsNoTracking().Include(x => x.Institution).Include(x => x.Exhibits).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public async Task<IActionResult> Create()
    {
        await LoadChoicesAsync();
        return View(new Collection());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,InstitutionId")] Collection item)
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
        var item = await _context.Collections.FindAsync(id);
        if (item == null) return NotFound();
        await LoadChoicesAsync(item);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, [Bind("Id,Name,Description,InstitutionId")] Collection item)
    {
        if (id != item.Id) return BadRequest();
        if (!await _context.Collections.AnyAsync(x => x.Id == id)) return NotFound();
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
                if (!await _context.Collections.AnyAsync(x => x.Id == id)) return NotFound();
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
        var item = await _context.Collections.AsNoTracking().Include(x => x.Institution).Include(x => x.Exhibits).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
    {
        var item = await _context.Collections.Include(x => x.Institution).Include(x => x.Exhibits).FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        // Проверяваме зависимите записи, без каскадно изтриване.
        if (await _context.Exhibits.AnyAsync(x => x.CollectionId == id))
        {
            ModelState.AddModelError("", "Записът има свързани експонати и не може да бъде изтрит. Първо ги преместете или изтрийте.");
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

    private async Task LoadChoicesAsync(Collection? item = null)
    {
        ViewBag.InstitutionId = new SelectList(await _context.Institutions.AsNoTracking().OrderBy(x => x.Name).ToListAsync(), "Id", "Name", item?.InstitutionId);
    }

    private async Task ValidateRelationsAsync(Collection item)
    {
        if (!await _context.Institutions.AnyAsync(x => x.Id == item.InstitutionId))
            ModelState.AddModelError(nameof(item.InstitutionId), "Изберете съществуващ запис: институция.");
    }
}
