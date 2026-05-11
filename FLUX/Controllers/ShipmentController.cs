using FluxLogistics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FluxLogistics.Controllers
{
    public class ShipmentController : Controller
    {
        private readonly FluxDbContext _context;

        public ShipmentController(FluxDbContext context)
        {
            _context = context;
        }

        // Страница за проследяване на пратка
        public IActionResult Track()
        {
            return View();
        }

        // Търсене по номер за проследяване
        [HttpPost]
        public async Task<IActionResult> Track(string trackingNumber)
        {
            var shipment = await _context.Shipments
                .Include(s => s.StatusHistory)
                .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);

            if (shipment == null)
            {
                ViewBag.Error = "Пратката не е намерена.";
                return View();
            }

            return View(shipment);
        }
    }
}