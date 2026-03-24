using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Controllers
{
    public class SakinController : Controller
    {
        private readonly SiteDbContext _context;

        public SakinController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? q, int? blokId)
        {
            var query = _context.Sakinler
                .Include(s => s.Daire)
                .ThenInclude(d => d.Blok)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(s =>
                    s.AdSoyad.Contains(q) ||
                    (s.Telefon != null && s.Telefon.Contains(q)) ||
                    (s.Email != null && s.Email.Contains(q)) ||
                    s.Daire!.DaireNo.Contains(q) ||
                    s.Daire.Blok!.BlokAdi.Contains(q));
            }

            if (blokId.HasValue)
                query = query.Where(s => s.Daire!.BlokId == blokId.Value);

            var sakinler = await query
                .OrderBy(s => s.AdSoyad)
                .ToListAsync();

            ViewBag.Bloklar = new SelectList(await _context.Bloklar.OrderBy(b => b.BlokAdi).ToListAsync(), "Id", "BlokAdi", blokId);
            ViewBag.Arama = q;
            ViewBag.ToplamSakin = await _context.Sakinler.CountAsync();
            ViewBag.BuAyEklenen = await _context.Sakinler.CountAsync(s => s.GirisTarihi.Month == DateTime.Now.Month && s.GirisTarihi.Year == DateTime.Now.Year);

            return View(sakinler);
        }

        public IActionResult Create()
        {
            var daireler = _context.Daireler.Include(d => d.Blok).Select(d => new {
                Id = d.Id,
                Ad = $"{d.Blok.BlokAdi} - No: {d.DaireNo}"
            }).ToList();

            ViewBag.Daireler = new SelectList(daireler, "Id", "Ad");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sakin sakin)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sakin);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Sakin başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            
            var daireler = _context.Daireler.Include(d => d.Blok).Select(d => new {
                Id = d.Id,
                Ad = $"{d.Blok.BlokAdi} - No: {d.DaireNo}"
            }).ToList();
            ViewBag.Daireler = new SelectList(daireler, "Id", "Ad", sakin.DaireId);
            return View(sakin);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var sakin = await _context.Sakinler.FindAsync(id);
            if (sakin == null) return NotFound();
            
            var daireler = _context.Daireler.Include(d => d.Blok).Select(d => new {
                Id = d.Id,
                Ad = $"{d.Blok.BlokAdi} - No: {d.DaireNo}"
            }).ToList();
            ViewBag.Daireler = new SelectList(daireler, "Id", "Ad", sakin.DaireId);
            return View(sakin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Sakin sakin)
        {
            if (id != sakin.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(sakin);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Sakin bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            
            var daireler = _context.Daireler.Include(d => d.Blok).Select(d => new {
                Id = d.Id,
                Ad = $"{d.Blok.BlokAdi} - No: {d.DaireNo}"
            }).ToList();
            ViewBag.Daireler = new SelectList(daireler, "Id", "Ad", sakin.DaireId);
            return View(sakin);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var sakin = await _context.Sakinler
                .Include(s => s.Daire)
                .ThenInclude(d => d.Blok)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sakin == null) return NotFound();
            return View(sakin);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sakin = await _context.Sakinler.FindAsync(id);
            if (sakin != null)
            {
                _context.Sakinler.Remove(sakin);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Sakin silindi.";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sakin = await _context.Sakinler
                .Include(s => s.Daire)
                .ThenInclude(d => d.Blok)
                .Include(s => s.Daire!.Aidatlar)
                .Include(s => s.Daire!.Abonelikler)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sakin == null) return NotFound();

            return View(sakin);
        }
    }
}
