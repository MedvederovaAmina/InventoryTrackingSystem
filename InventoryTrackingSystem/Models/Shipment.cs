namespace InventoryTrackingSystem.Models
{
    public enum ShipmentType
    {
        Incoming,
        Outgoing
    }

    public class Shipment
    {
        public int Id { get; set; }
        public ShipmentType Type { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime ShipmentDate { get; set; } = DateTime.Now;
        public string Notes { get; set; } = string.Empty;
        public string SupplierReceiver { get; set; } = string.Empty;
    }
}