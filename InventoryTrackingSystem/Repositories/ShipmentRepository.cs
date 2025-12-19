using InventoryTrackingSystem.Models;

namespace InventoryTrackingSystem.Repositories
{
    public class ShipmentRepository : IShipmentRepository
    {
        private List<Shipment> _shipments = new List<Shipment>();
        private int _nextId = 1;

        public ShipmentRepository()
        {
            // Тестовые данные
            _shipments.Add(new Shipment
            {
                Id = _nextId++,
                Type = ShipmentType.Incoming,
                ProductId = 1,
                Quantity = 10,
                SupplierReceiver = "Поставщик ООО Техника",
                Notes = "Первая поставка"
            });

            _shipments.Add(new Shipment
            {
                Id = _nextId++,
                Type = ShipmentType.Outgoing,
                ProductId = 2,
                Quantity = 2,
                SupplierReceiver = "Клиент ИП Иванов",
                Notes = "Продажа"
            });
        }

        public Task<List<Shipment>> GetAllAsync()
        {
            return Task.FromResult(_shipments);
        }

        public Task<Shipment?> GetByIdAsync(int id)
        {
            var shipment = _shipments.FirstOrDefault(s => s.Id == id);
            return Task.FromResult(shipment);
        }

        public Task<Shipment> AddAsync(Shipment shipment)
        {
            shipment.Id = _nextId++;
            shipment.ShipmentDate = DateTime.Now;
            _shipments.Add(shipment);
            return Task.FromResult(shipment);
        }

        public Task<Shipment> UpdateAsync(Shipment shipment)
        {
            var existingShipment = _shipments.FirstOrDefault(s => s.Id == shipment.Id);
            if (existingShipment != null)
            {
                existingShipment.Type = shipment.Type;
                existingShipment.ProductId = shipment.ProductId;
                existingShipment.Quantity = shipment.Quantity;
                existingShipment.Notes = shipment.Notes;
                existingShipment.SupplierReceiver = shipment.SupplierReceiver;
            }
            return Task.FromResult(existingShipment ?? shipment);
        }

        public Task DeleteAsync(int id)
        {
            var shipment = _shipments.FirstOrDefault(s => s.Id == id);
            if (shipment != null)
            {
                _shipments.Remove(shipment);
            }
            return Task.CompletedTask;
        }
    }
}