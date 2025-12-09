using WarehouseManager.Shared;
using Blazored.LocalStorage;
using System.Threading.Tasks;

namespace WarehouseManager.Server.Services
{
    public class ProductService
    {
        private List<Product> _products = new();
        private readonly ILocalStorageService _localStorageService;

        public ProductService(ILocalStorageService localStorageService)
        {
            _localStorageService = localStorageService;
        }

        public List<Product> GetProducts() => _products;

        public async Task AddProduct(Product product)
        {
            product.Id = _products.Count + 1;
            _products.Add(product);

            await _localStorageService.SetItemAsync("products", _products);
        }

        public async Task DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
                await _localStorageService.SetItemAsync("products", _products);
            }
        }

        public async Task UpdateProduct(Product updated)
        {
            var product = _products.FirstOrDefault(x => x.Id == updated.Id);
            if (product != null)
            {
                product.Name = updated.Name;
                product.Location = updated.Location;
                product.Quantity = updated.Quantity;

                await _localStorageService.SetItemAsync("products", _products);
            }
        }

        public async Task LoadAsync()
        {
            var stored = await _localStorageService.GetItemAsync<List<Product>>("products");

            if (stored !=null)
            {
                _products = stored;
            }
        }
    }
}
