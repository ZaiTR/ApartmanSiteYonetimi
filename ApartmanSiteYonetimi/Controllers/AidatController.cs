using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Controllers
{
    public class AidatController : Controller
    {
        private readonly SiteDbContext _context;

        public AidatController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? q, bool? odendiMi)
        {
            var query = _context.Aidatlar
                .Include(a => a.Daire)
                .ThenInclude(d => d!.Blok)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(a =>
                    a.AidatAyi.Contains(q) ||
                    a.Daire!.DaireNo.Contains(q) ||
                    a.Daire.Blok!.BlokAdi.Contains(q));
            }

            if (odendiMi.HasValue)
                query = query.Where(a => a.OdendiMi == odendiMi.Value);

            var aidatlar = await query
                .OrderByDescending(a => a.OdendiMi)
                .ThenByDescending(a => a.AidatAyi)
                .ToListAsync();

            ViewBag.Arama = q;
            ViewBag.OdendiMi = odendiMi;
            ViewBag.ToplamTahakkuk = await _context.Aidatlar.SumAsync(a => (decimal?)a.Tutar) ?? 0;
            ViewBag.TahsilEdilen = await _context.Aidatlar.Where(a => a.OdendiMi).SumAsync(a => (decimal?)a.Tutar) ?? 0;
            ViewBag.BekleyenTutar = await _context.Aidatlar.Where(a => !a.OdendiMi).SumAsync(a => (decimal?)a.Tutar) ?? 0;

            return View(aidatlar);
        }

        public IActionResult Create()
        {
            var daireler = _context.Daireler.Include(d => d.Blok).Select(d => new {
                Id = d.Id,
                Ad = $"{(d.Blok != null ? d.Blok.BlokAdi : "Bloksuz")} - No: {d.DaireNo}"
            }).ToList();
            ViewBag.Daireler = new SelectList(daireler, "Id", "Ad");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Aidat aidat)
        {
            if (aidat.OdendiMi && !aidat.OdemeTarihi.HasValue)
                aidat.OdemeTarihi = DateTime.Now;

            if (ModelState.IsValid)
            {
                _context.Add(aidat);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Aidat kaydı oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }
            var daireler = _context.Daireler.Include(d => d.Blok).Select(d => new {
                Id = d.Id,
                Ad = $"{(d.Blok != null ? d.Blok.BlokAdi : "Bloksuz")} - No: {d.DaireNo}"
            }).ToList();
            ViewBag.Daireler = new SelectList(daireler, "Id", "Ad", aidat.DaireId);
            return View(aidat);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var aidat = await _context.Aidatlar.FindAsync(id);
            if (aidat == null) return NotFound();

            var daireler = _context.Daireler.Include(d => d.Blok).Select(d => new {
                Id = d.Id,
                Ad = $"{(d.Blok != null ? d.Blok.BlokAdi : "Bloksuz")} - No: {d.DaireNo}"
            }).ToList();
            ViewBag.Daireler = new SelectList(daireler, "Id", "Ad", aidat.DaireId);
            return View(aidat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Aidat aidat)
        {
            if (id != aidat.Id) return NotFound();

            if (aidat.OdendiMi && !aidat.OdemeTarihi.HasValue)
                aidat.OdemeTarihi = DateTime.Now;

            if (!aidat.OdendiMi)
                aidat.OdemeTarihi = null;

            if (ModelState.IsValid)
            {
                _context.Update(aidat);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Aidat kaydı güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            var daireler = _context.Daireler.Include(d => d.Blok).Select(d => new {
                Id = d.Id,
                Ad = $"{(d.Blok != null ? d.Blok.BlokAdi : "Bloksuz")} - No: {d.DaireNo}"
            }).ToList();
            ViewBag.Daireler = new SelectList(daireler, "Id", "Ad", aidat.DaireId);
            return View(aidat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePaid(int id)
        {
            var aidat = await _context.Aidatlar.FindAsync(id);
            if (aidat == null) return NotFound();

            aidat.OdendiMi = !aidat.OdendiMi;
            aidat.OdemeTarihi = aidat.OdendiMi ? DateTime.Now : null;

            await _context.SaveChangesAsync();
            TempData["Mesaj"] = aidat.OdendiMi ? "Aidat ödendi olarak işaretlendi." : "Aidat beklemede olarak güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var aidat = await _context.Aidatlar
                .Include(a => a.Daire)
                .ThenInclude(d => d!.Blok)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aidat == null) return NotFound();
            return View(aidat);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aidat = await _context.Aidatlar.FindAsync(id);
            if (aidat != null)
            {
                _context.Aidatlar.Remove(aidat);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Aidat kaydı silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
