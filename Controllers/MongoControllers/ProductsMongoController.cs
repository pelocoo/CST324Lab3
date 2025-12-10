using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyGuitarShop.Common.DTOs;
using MyGuitarShop.Common.Enums;
using MyGuitarShop.Data.EFCore.Entities;
using MyGuitarShop.Data.MongoDb.Models;
using MyGuitarShop.Data.MongoDb.Services;

namespace CST324Lab3MyGuitarShop.api.Controllers.MongoControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsMongoController(
        ILogger<ProductsMongoController> logger,
        MongoProductService productService
        ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var products = await productService.GetAllAsync();
                if (products.Count() != 0)
                {
                    return Ok(products);

                }
                return NotFound("No products found in MongoDB");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, message: "Error retrieving products from MongoDB");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(string id)
        {
            try
            {
                var product = await productService.FindByIdAsync(id);
                if (product != null)
                {
                    return Ok(product);
                }
                return NotFound($"Product with ID {id} not found in MongoDB");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, message: $"Error retrieving product with ID {id} from MongoDB");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductAsync(ProductDto product)
        {
            try
            {
                var model = new ProductModel
                {
                    Category = CategoryType.None,
                    ProductCode = product.ProductCode,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    ListPrice = product.ListPrice,
                    DiscountPercent = product.DiscountPercent,

                };

                if (await productService.InsertAsync(model))
                {
                    return Ok($"New product inserted");
                }
                return BadRequest("Failed to insert new product into MongoDB");

            }
            catch (Exception ex)
            {
                logger.LogError(ex, message: "Error creating product in MongoDB");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProductAsync(string id, ProductDto product)
        {
            try
            {
                var existingProduct = await productService.FindByIdAsync(id);
                if (existingProduct == null)
                {
                    return NotFound($"Product with id {id} not found in MongoDB");
                }
                existingProduct.ProductCode = product.ProductCode;
                existingProduct.ProductName = product.ProductName;
                existingProduct.Description = product.Description;
                existingProduct.Category = CategoryType.None;
                existingProduct.ListPrice = product.ListPrice;
                existingProduct.DiscountPercent = product.DiscountPercent;
                if (await productService.UpdateAsync(id, existingProduct))
                {
                    return Ok($"Product with id {id} updated");
                }
                return BadRequest("Failed to update product in MongoDB");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating Product with id: {ProductID} in MongoDB", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal Server Error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductAsync(string id)
        {
            try
            {
                var existingProduct = await productService.FindByIdAsync(id);
                if (existingProduct == null)
                {
                    return NotFound($"Product with id {id} not found in MongoDB");
                }
                if (await productService.DeleteAsync(id))
                {
                    return Ok($"Product with id {id} deleted");
                }
                return BadRequest("Failed to delete product from MongoDB");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting Product with id: {ProductID} from MongoDB", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal Server Error");
            }

        }
    }
}
