namespace InventoryDashboard.Api.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        // These tell C# exactly which Order and which Product this item belongs to
        public Order? Order { get; set; }
        public Product? Product { get; set; }
    }
}
