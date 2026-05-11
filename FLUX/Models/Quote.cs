namespace FluxLogistics.Models
{
    public class Quote
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string CargoDescription { get; set; }
        public double Weight { get; set; }
        public DateTime RequestedAt { get; set; }
        public bool IsContacted { get; set; }
    }
}