using CosmosDB_DotNet.API.Models.Domain;
using CosmosDB_DotNet.API.Services;
using Microsoft.Azure.Cosmos.Serialization.HybridRow.Schemas;

namespace CosmosDB_DotNet.API.Managers
{
    public interface IProductManager
    {
        Task<Product> AddProduct(Product product);
        Task<bool> DeleteProduct(string id,string partitionKey);
        Task<Product?> UpdateProduct(string id, Product product);
        Task<Product?> GetProductById(string id, string partitionKey);
        Task<List<Product>> GetAllProducts();
    }

    public class ProductManager : IProductManager
    {
        private IProductService _productService;
        public ProductManager(IProductService productService)
        {
            _productService = productService;
        }

        public Task<Product> AddProduct(Product product)
        {
            product.Id = Guid.NewGuid().ToString();
            return _productService.AddProduct(product);
        }

        public async Task<bool> DeleteProduct(string id, string partitionKey)
        {
            return await _productService.DeleteProduct(id, partitionKey);
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _productService.GetAllProducts();
        }

        public async Task<Product?> GetProductById(string id, string partitionKey)
        {
            return await _productService.GetProductById(id, partitionKey);
        }

        public async Task<Product?> UpdateProduct(string id, Product product)
        {
            return await _productService.UpdateProduct(id, product);
        }
    }
}
