namespace SmartPOS_System.Models
{
    /// <summary>
    /// Represents a product entity from inventory.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductID { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double Price { get; set; }
    }
}
