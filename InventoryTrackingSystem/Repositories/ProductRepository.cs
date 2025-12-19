using InventoryTrackingSystem.Models;

namespace InventoryTrackingSystem.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private List<Product> _products = new List<Product>();
        private int _nextId = 1;

        public ProductRepository()
        {
            // Тестовые данные
            _products.Add(new Product { Id = _nextId++, Name = "Ноутбук", Quantity = 5, MinimumStock = 3, Price = 45000, Category = "Электроника", Location = "Стеллаж A1" });
            _products.Add(new Product { Id = _nextId++, Name = "Монитор", Quantity = 8, MinimumStock = 4, Price = 15000, Category = "Электроника", Location = "Стеллаж A2" });
            _products.Add(new Product { Id = _nextId++, Name = "Клавиатура", Quantity = 15, MinimumStock = 10, Price = 2500, Category = "Периферия", Location = "Стеллаж B1" });
        }

        public Task<List<Product>> GetAllAsync()
        {
            return Task.FromResult(_products);
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task<Product> AddAsync(Product product)
        {
            product.Id = _nextId++;
            product.LastUpdated = DateTime.Now;
            _products.Add(product);
            Console.WriteLine($"Продукт '{product.Name}' добавлен с ID: {product.Id}");
            return Task.FromResult(product);
        }

        public Task<Product> UpdateAsync(Product product)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Quantity = product.Quantity;
                existingProduct.MinimumStock = product.MinimumStock;
                existingProduct.Price = product.Price;
                existingProduct.Category = product.Category;
                existingProduct.Location = product.Location;
                existingProduct.LastUpdated = DateTime.Now;

                Console.WriteLine($"Продукт {product.Id} обновлен");
            }
            return Task.FromResult(existingProduct ?? product);
        }

        public Task DeleteAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
                Console.WriteLine($"Продукт {id} удален");
            }
            return Task.CompletedTask;
        }

        // Добавьте этот метод
        public Task<List<Product>> GetLowStockProductsAsync()
        {
            var lowStock = _products.Where(p => p.Quantity <= p.MinimumStock).ToList();
            return Task.FromResult(lowStock);
        }
    }
}