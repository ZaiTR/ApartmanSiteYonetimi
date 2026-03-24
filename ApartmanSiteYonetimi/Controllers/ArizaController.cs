using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Controllers
{
    public class ArizaController : Controller
    {
        private readonly SiteDbContext _context;

        public ArizaController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var arizalar = await _context.ArizaKayitlari
                .Include(a => a.Daire)
                .ThenInclude(d => d!.Blok)
                .OrderByDescending(a => a.KayitTarihi)
                .ToListAsync();
            return View(arizalar);
        }

        // GET: Ariza/Create
        public IActionResult Create()
        {
            ViewBag.Daireler = _context.Daireler
                .Include(d => d.Blok)
                .Select(d => new
                {
                    Id = d.Id,
                    Ad = $"{d.Blok!.BlokAdi} - No: {d.DaireNo}"
                })
                .ToList();
            return View();
        }

        // POST: Ariza/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ArizaKaydi ariza)
        {
            if (ModelState.IsValid)
            {
                ariza.KayitTarihi = DateTime.Now;
                ariza.Durum = "Beklemede";
                _context.Add(ariza);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Arıza kaydı başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Daireler = _context.Daireler
                .Include(d => d.Blok)
                .Select(d => new
                {
                    Id = d.Id,
                    Ad = $"{d.Blok!.BlokAdi} - No: {d.DaireNo}"
                })
                .ToList();
            return View(ariza);
        }

        // GET: Ariza/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ariza = await _context.ArizaKayitlari
                .Include(a => a.Daire)
                .ThenInclude(d => d!.Blok)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ariza == null) return NotFound();

            ViewBag.Durumlar = new List<string> { "Beklemede", "Devam Ediyor", "Çözüldü", "İptal Edildi" };
            return View(ariza);
        }

        // POST: Ariza/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ArizaKaydi ariza)
        {
            if (id != ariza.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (ariza.Durum == "Çözüldü" && ariza.CozumTarihi == null)
                    {
                        ariza.CozumTarihi = DateTime.Now;
                    }
                    else if (ariza.Durum != "Çözüldü")
                    {
                        ariza.CozumTarihi = null;
                    }

                    _context.Update(ariza);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Arıza kaydı güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ArizaExists(ariza.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Durumlar = new List<string> { "Beklemede", "Devam Ediyor", "Çözüldü", "İptal Edildi" };
            return View(ariza);
        }

        // GET: Ariza/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ariza = await _context.ArizaKayitlari
                .Include(a => a.Daire)
                .ThenInclude(d => d!.Blok)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ariza == null) return NotFound();

            return View(ariza);
        }

        // POST: Ariza/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ariza = await _context.ArizaKayitlari.FindAsync(id);
            if (ariza != null)
            {
                _context.ArizaKayitlari.Remove(ariza);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Arıza kaydı silindi.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ArizaExists(int id)
        {
            return _context.ArizaKayitlari.Any(e => e.Id == id);
        }
    }
}
