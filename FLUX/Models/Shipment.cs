namespace FluxLogistics.Models
{
    public class Shipment
    {
        public int Id { get; set; }
        public string TrackingNumber { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CurrentStatus { get; set; }
        public List<ShipmentStatus> StatusHistory { get; set; }
    }
}