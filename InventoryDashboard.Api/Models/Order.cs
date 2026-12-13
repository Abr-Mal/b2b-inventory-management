namespace InventoryDashboard.Api.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        // This tells C# that one Order contains a list of many OrderItems
public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
