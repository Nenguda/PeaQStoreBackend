namespace PeaQStoreBackend.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } // Pending, Complete

        public string ItemsJson { get; set; } // Cart items stored as JSON
    }
}