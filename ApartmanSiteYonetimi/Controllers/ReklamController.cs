using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace ApartmanSiteYonetimi.Controllers
{
    public class ReklamController : Controller
    {
        private readonly SiteDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ReklamController(SiteDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var reklamlar = await _context.Reklamlar
                .OrderByDescending(r => r.EklenmeTarihi)
                .ToListAsync();
            return View(reklamlar);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reklam reklam, IFormFile? resimDosyasi)
        {
            if (ModelState.IsValid)
            {
                if (resimDosyasi != null && resimDosyasi.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "reklamlar");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(resimDosyasi.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await resimDosyasi.CopyToAsync(fileStream);
                    }
                    reklam.GorselYolu = "/images/reklamlar/" + uniqueFileName;
                }
                else
                {
                    ModelState.AddModelError("GorselYolu", "Lütfen bir görsel yükleyin.");
                    return View(reklam);
                }

                reklam.EklenmeTarihi = DateTime.Now;
                _context.Add(reklam);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Reklam başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(reklam);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var reklam = await _context.Reklamlar.FindAsync(id);
            if (reklam == null) return NotFound();

            return View(reklam);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Reklam reklam, IFormFile? resimDosyasi)
        {
            if (id != reklam.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (resimDosyasi != null && resimDosyasi.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "reklamlar");
                        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(resimDosyasi.FileName);
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await resimDosyasi.CopyToAsync(fileStream);
                        }

                        if (!string.IsNullOrEmpty(reklam.GorselYolu))
                        {
                            string oldFilePath = Path.Combine(_env.WebRootPath, reklam.GorselYolu.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        reklam.GorselYolu = "/images/reklamlar/" + uniqueFileName;
                    }

                    _context.Update(reklam);
                    await _context.SaveChangesAsync();
                    TempData["Mesaj"] = "Reklam başarıyla güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReklamExists(reklam.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(reklam);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var reklam = await _context.Reklamlar.FindAsync(id);
            if (reklam != null)
            {
                if (!string.IsNullOrEmpty(reklam.GorselYolu))
                {
                    string oldFilePath = Path.Combine(_env.WebRootPath, reklam.GorselYolu.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                _context.Reklamlar.Remove(reklam);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Reklam başarıyla silindi.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ReklamExists(int id)
        {
            return _context.Reklamlar.Any(e => e.Id == id);
        }
    }
}
