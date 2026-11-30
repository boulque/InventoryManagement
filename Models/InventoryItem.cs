namespace InventoryManagement.Models
{
    public class InventoryItem
    {
        public int ID { get; set; }
        public int ProductID { get; set; }
        public Product Product { get; set; } = null!;

        public int WarehouseID { get; set; }
        public Warehouse Warehouse { get; set; } = null!;

        public int Quantity { get; set; }

        public DateTimeOffset LastUpdate { get; set; }
    }
}