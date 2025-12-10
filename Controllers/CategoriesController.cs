using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyGuitarShop.Common.Interfaces;
using MyGuitarShop.Common.DTOs;
using MyGuitarShop.Data.Ado.Entities;

namespace CST324Lab3MyGuitarShop.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(
        ILogger<CategoriesController> logger,
        IRepository<CategoryEntity, int> repo
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var categories = await repo.GetAllAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Categories");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var category = await repo.FindByIdAsync(id);
                if (category == null)
                    return NotFound();

                return Ok(category);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Category with ID {CategoryID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategoryAsync(CategoryEntity newCategory)
        {
            try
            {
                var created = await repo.InsertAsync(newCategory);
                return Ok($"{created} categories created");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating new Category");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> UpdateCategoryAsync(int id, CategoryEntity updatedCategory)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"Category with id {id} not found");

                var updated = await repo.UpdateAsync(id, updatedCategory);
                return Ok($"{updated} categories updated");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating Category with ID {CategoryID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoryAsync(int id)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"Category with id {id} not found");

                var deleted = await repo.DeleteAsync(id);
                return Ok($"{deleted} categories deleted");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting Category with ID {CategoryID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
