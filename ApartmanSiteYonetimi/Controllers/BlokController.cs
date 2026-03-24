using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Controllers
{
    public class BlokController : Controller
    {
        private readonly SiteDbContext _context;

        public BlokController(SiteDbContext context)
        {
            _context = context;
        }

        // 1. LİSTELEME (Index)
        public async Task<IActionResult> Index()
        {
            var bloklar = await _context.Bloklar.ToListAsync();
            return View(bloklar);
        }

        // 2. EKLEME (Create) - Form Sayfası
        public IActionResult Create()
        {
            return View();
        }

        // 2. EKLEME (Create) - Kayıt İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Blok blok)
        {
            if (ModelState.IsValid)
            {
                _context.Add(blok);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Blok başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(blok);
        }

        // 3. DÜZENLEME (Edit) - Form Sayfası
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var blok = await _context.Bloklar.FindAsync(id);
            if (blok == null) return NotFound();
            return View(blok);
        }

        // 3. DÜZENLEME (Edit) - Güncelleme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Blok blok)
        {
            if (id != blok.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(blok);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Blok güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(blok);
        }

        // 4. SİLME (Delete) - Onay Sayfası
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var blok = await _context.Bloklar.FirstOrDefaultAsync(m => m.Id == id);
            if (blok == null) return NotFound();
            return View(blok);
        }

        // 4. SİLME (Delete) - Silme İşlemi
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var blok = await _context.Bloklar.FindAsync(id);
            if (blok != null)
            {
                _context.Bloklar.Remove(blok);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Blok silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
