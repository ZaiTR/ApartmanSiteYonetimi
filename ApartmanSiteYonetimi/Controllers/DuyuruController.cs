using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Controllers
{
    public class DuyuruController : Controller
    {
        private readonly SiteDbContext _context;

        public DuyuruController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var duyurular = await _context.Duyurular
                .OrderByDescending(d => d.Tarih)
                .ToListAsync();
            return View(duyurular);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Duyuru duyuru)
        {
            if (ModelState.IsValid)
            {
                duyuru.Tarih = DateTime.Now;
                _context.Add(duyuru);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Duyuru başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }
            return View(duyuru);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var duyuru = await _context.Duyurular.FindAsync(id);
            if (duyuru == null) return NotFound();

            return View(duyuru);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Duyuru duyuru)
        {
            if (id != duyuru.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(duyuru);
                    await _context.SaveChangesAsync();
                    TempData["Mesaj"] = "Duyuru başarıyla güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DuyuruExists(duyuru.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(duyuru);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var duyuru = await _context.Duyurular.FindAsync(id);
            if (duyuru != null)
            {
                _context.Duyurular.Remove(duyuru);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Duyuru başarıyla silindi.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DuyuruExists(int id)
        {
            return _context.Duyurular.Any(e => e.Id == id);
        }
    }
}
