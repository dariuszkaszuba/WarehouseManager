using WarehouseManager.Shared;

namespace WarehouseManager.Server.Services
{
    public class ProductService
    {
        private readonly List<Product> _products = new List<Product>();

        public List<Product> GetProducts() => _products;

        public void AddProduct(Product product)
        {
            product.Id = _products.Count + 1;
            _products.Add(product);
        }
    }
}
