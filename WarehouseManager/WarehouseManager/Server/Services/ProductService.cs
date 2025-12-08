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

        public void DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }

        public void UpdateProduct(Product updated)
        {
            var product = _products.FirstOrDefault(x => x.Id == updated.Id);
            if (product != null)
            {
                product.Name = updated.Name;
                product.Location = updated.Location;
                product.Quantity = updated.Quantity;
            }
        }
    }
}
