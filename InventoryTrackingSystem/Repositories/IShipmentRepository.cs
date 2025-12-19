using InventoryTrackingSystem.Models;

namespace InventoryTrackingSystem.Repositories
{
    public interface IShipmentRepository
    {
        Task<List<Shipment>> GetAllAsync();
        Task<Shipment?> GetByIdAsync(int id);
        Task<Shipment> AddAsync(Shipment shipment);
        Task<Shipment> UpdateAsync(Shipment shipment);
        Task DeleteAsync(int id);
    }
}