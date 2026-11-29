namespace InventoryManagement
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Supplier { get; set; }
        public string Status { get; set; }

        public decimal TotalStockValue => Quantity * UnitPrice;

        public Product() { }

        public Product(int id, string name, string category, int quantity, decimal price, string supplier, string status)
        {
            ProductID = id;
            ProductName = name;
            Category = category;
            Quantity = quantity;
            UnitPrice = price;
            Supplier = supplier;
            Status = status;
        }
    }
}
