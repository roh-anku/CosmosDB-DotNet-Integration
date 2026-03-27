using CosmosDB_DotNet.API.Models.Domain;

namespace CosmosDB_DotNet.API.Services
{
    public interface IProductService
    {
        Task<Product> AddProduct(Product product);
        Task<bool> DeleteProduct(string id,string partitionKey);
        Task<Product?> UpdateProduct(string id, Product product);
        Task<Product?> GetProductById(string id, string partitionKey);
        Task<List<Product>> GetAllProducts();
    }
}
