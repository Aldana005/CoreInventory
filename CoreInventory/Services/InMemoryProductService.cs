using CoreInventory.Models;

namespace CoreInventory.Services
{
    public class InMemoryProductService
    {
        private readonly List<Product> _products;
        public InMemoryProductService()
        {
            // Cargamos algunos datos simulados por defecto
            _products = new List<Product>
            {
                new Product { Id = 1, Name = "Perfume Árabe Oud Elite", Price = 45000m, Stock = 10 },
                new Product { Id = 2, Name = "Perfume Árabe Amber Rose", Price = 52000m, Stock = 5 },
                new Product { Id = 3, Name = "Perfume Árabe Musk Gold", Price = 38000m, Stock = 20 }
            };
        }

        // Método que va a usar el controlador para pedir la lista
        public List<Product> GetAllProducts()
        {
            return _products;
        }
    }
}

