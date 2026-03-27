using CosmosDB_DotNet.API.Models.Domain;
using Microsoft.Azure.Cosmos;

namespace CosmosDB_DotNet.API.Services
{
    public class ProductService : IProductService
    {
        private readonly Container _container;
        public ProductService(IConfiguration configuration)
        {
            var client = new CosmosClient(configuration["CosmosDb:URI"], configuration["CosmosDb:Key"]);
            var database = client.GetDatabase(configuration["CosmosDb:DatabaseName"]);
            _container = database.GetContainer("Products");
        }

        public async Task<Product> AddProduct(Product product)
        {
            await _container.CreateItemAsync<Product>(product, new PartitionKey(product.Category));
            return product;
        }

        public async Task<bool> DeleteProduct(string id, string partitionKey)
        {
            var product = await GetProductById(id, partitionKey);

            if (product is not null)
            {
                await _container.DeleteItemAsync<Product>(id, new PartitionKey(partitionKey));
                return true;
            }
            return false;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            var query = _container.GetItemQueryIterator<Product>("SELECT * FROM c");
            var products = new List<Product>();

            while (query.HasMoreResults)
            {
                var pageResults = await query.ReadNextAsync();
                products.AddRange(pageResults);
            }
            return products;
        }

        public async Task<Product?> GetProductById(string id, string partitionKey)
        {
            var response = await _container.ReadItemAsync<Product>(id, new PartitionKey(partitionKey));
            return response.Resource;
        }

        public async Task<Product?> UpdateProduct(string id, Product product)
        {
            if (GetProductById(id, product.Category) is not null)
            {
                product.Id = id;
                await _container.ReplaceItemAsync(product, id, new PartitionKey(product.Category));
                return product;
            }

            return null;
        }
    }
}
