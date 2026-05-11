using FLUX.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FluxLogistics.Models
{
    public class FluxDbContext : IdentityDbContext<IdentityUser>
    {
        public FluxDbContext(DbContextOptions<FluxDbContext> options) : base(options)
        {
        }

        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<ShipmentStatus> ShipmentStatuses { get; set; }
        public DbSet<Quote> Quotes { get; set; }
    }
}