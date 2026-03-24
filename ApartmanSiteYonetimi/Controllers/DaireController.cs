using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Controllers
{
    public class DaireController : Controller
    {
        private readonly SiteDbContext _context;

        public DaireController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? blokId, bool? aktifMi, bool? doluMu)
        {
            var query = _context.Daireler
                .Include(d => d.Blok)
                .Include(d => d.Sakinler)
                .AsQueryable();

            if (blokId.HasValue)
                query = query.Where(d => d.BlokId == blokId.Value);

            if (aktifMi.HasValue)
                query = query.Where(d => d.DurumAktifMi == aktifMi.Value);

            if (doluMu.HasValue)
            {
                query = doluMu.Value
                    ? query.Where(d => d.Sakinler.Any())
                    : query.Where(d => !d.Sakinler.Any());
            }

            var daireler = await query
                .OrderBy(d => d.Blok!.BlokAdi)
                .ThenBy(d => d.DaireNo)
                .ToListAsync();

            ViewBag.Bloklar = new SelectList(await _context.Bloklar.OrderBy(b => b.BlokAdi).ToListAsync(), "Id", "BlokAdi", blokId);
            ViewBag.AktifMi = aktifMi;
            ViewBag.DoluMu = doluMu;
            ViewBag.ToplamDaire = await _context.Daireler.CountAsync();
            ViewBag.DoluDaire = await _context.Daireler.CountAsync(d => d.Sakinler.Any());
            ViewBag.BosDaire = await _context.Daireler.CountAsync(d => !d.Sakinler.Any());

            return View(daireler);
        }

        public IActionResult Create()
        {
            ViewBag.Bloklar = new SelectList(_context.Bloklar, "Id", "BlokAdi");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Daire daire)
        {
            if (ModelState.IsValid)
            {
                _context.Add(daire);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Daire başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Bloklar = new SelectList(_context.Bloklar, "Id", "BlokAdi", daire.BlokId);
            return View(daire);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var daire = await _context.Daireler.FindAsync(id);
            if (daire == null) return NotFound();
            
            ViewBag.Bloklar = new SelectList(_context.Bloklar, "Id", "BlokAdi", daire.BlokId);
            return View(daire);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Daire daire)
        {
            if (id != daire.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(daire);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Daire güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Bloklar = new SelectList(_context.Bloklar, "Id", "BlokAdi", daire.BlokId);
            return View(daire);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var daire = await _context.Daireler.Include(d => d.Blok).FirstOrDefaultAsync(m => m.Id == id);
            if (daire == null) return NotFound();
            return View(daire);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var daire = await _context.Daireler.FindAsync(id);
            if (daire != null)
            {
                _context.Daireler.Remove(daire);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Daire silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
