using FLUX.Models;
using FluxLogistics.Models;
using Microsoft.AspNetCore.Mvc;

namespace FluxLogistics.Controllers
{
    public class QuoteController : Controller
    {
        private readonly FluxDbContext _context;

        public QuoteController(FluxDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(Quote quote)
        {
            if (ModelState.IsValid)
            {
                quote.RequestedAt = DateTime.Now;
                quote.IsContacted = false;
                _context.Quotes.Add(quote);
                await _context.SaveChangesAsync();
                ViewBag.Success = "Talebiniz alındı, en kısa sürede iletişime geçeceğiz.";
                return View();
            }
            return View(quote);
        }
    }
}