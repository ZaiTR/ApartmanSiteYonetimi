using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Data;

namespace ApartmanSiteYonetimi.ViewComponents
{
    public class ReklamAlanlariViewComponent : ViewComponent
    {
        private readonly SiteDbContext _context;

        public ReklamAlanlariViewComponent(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(string konum)
        {
            var reklamlar = await _context.Reklamlar
                .Where(r => r.AktifMi && r.Konum == konum)
                .OrderByDescending(r => r.EklenmeTarihi)
                .ToListAsync();

            return View(reklamlar);
        }
    }
}
