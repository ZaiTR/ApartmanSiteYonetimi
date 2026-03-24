using Microsoft.AspNetCore.Mvc;

namespace ApartmanSiteYonetimi.Controllers
{
    public class PaylasimController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Sosyal Paylaşımlar";
            return View();
        }
    }
}
