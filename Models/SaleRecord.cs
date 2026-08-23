namespace SmartPOS_System.Models
{
    /// <summary>
    /// Represents a persisted sales transaction.
    /// </summary>
    public class SaleRecord
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double TotalAmount { get; set; }
        public string SaleDate { get; set; } = string.Empty;
    }
}
