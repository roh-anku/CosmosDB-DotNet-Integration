using CosmosDB_DotNet.API.Managers;
using CosmosDB_DotNet.API.Models.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CosmosDB_DotNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoSQLCrudController : ControllerBase
    {
        private readonly IProductManager _productManager;
        public NoSQLCrudController(IProductManager productManager)
        {
            _productManager = productManager;
        }

        [HttpPost]
        [Route("CreateProduct")]
        public async Task<IActionResult> Create([FromBody] Product productDto) //we will conver this domain model to DTO later.
        {
            return Ok(await _productManager.AddProduct(productDto));
        }

        [HttpPut]
        [Route("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct([FromQuery] string id,[FromBody] Product productDto) //we will conver this domain model to DTO later.
        {
            return Ok(await _productManager.UpdateProduct(id,productDto));
        }

        [HttpDelete]
        [Route("DeleteProduct")]
        public async Task<IActionResult> Delete([FromQuery] string id, string partitionKey) //we will conver this domain model to DTO later.
        {
            return Ok(await _productManager.DeleteProduct(id, partitionKey));
        }

        [HttpGet]
        [Route("GetProductById")]
        public async Task<IActionResult> GetById(string id,string partitionKey)
        {
            var product = await _productManager.GetProductById(id, partitionKey);

            if (product is null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpGet]
        [Route("GetAllProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productManager.GetAllProducts();

            if (products is null)
                return NotFound();

            return Ok(products);
        }


    }
}
