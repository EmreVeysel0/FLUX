using FLUX.Models;

namespace FluxLogistics.Models
{
    public class ShipmentStatus
    {
        public int Id { get; set; }
        public int ShipmentId { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Shipment Shipment { get; set; }
    }
}