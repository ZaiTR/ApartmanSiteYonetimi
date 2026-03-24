using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Controllers
{
    public class GiderController : Controller
    {
        private readonly SiteDbContext _context;

        public GiderController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var giderler = await _context.Giderler
                .OrderByDescending(g => g.Tarih)
                .ToListAsync();
            return View(giderler);
        }

        // GET: Gider/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Gider/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Gider gider)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gider);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Gider kaydı eklendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(gider);
        }

        // GET: Gider/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var gider = await _context.Giderler.FindAsync(id);
            if (gider == null) return NotFound();
            return View(gider);
        }

        // POST: Gider/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Gider gider)
        {
            if (id != gider.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(gider);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Gider kaydı güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(gider);
        }

        // GET: Gider/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var gider = await _context.Giderler
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gider == null) return NotFound();
            return View(gider);
        }

        // POST: Gider/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gider = await _context.Giderler.FindAsync(id);
            if (gider != null)
            {
                _context.Giderler.Remove(gider);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Gider kaydı silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
