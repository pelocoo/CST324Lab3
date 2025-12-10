using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyGuitarShop.Common.Interfaces;
using MyGuitarShop.Common.DTOs;
using MyGuitarShop.Data.Ado.Entities;

namespace CST324Lab3MyGuitarShop.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministratorsController(
        ILogger<AdministratorsController> logger,
        IRepository<AdministratorEntity, int> repo
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var admins = await repo.GetAllAsync();
                return Ok(admins);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Administrators");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var admin = await repo.FindByIdAsync(id);
                if (admin == null)
                    return NotFound();

                return Ok(admin);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Administrator with ID {AdminID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdminAsync(AdministratorEntity newAdmin)
        {
            try
            {
                var created = await repo.InsertAsync(newAdmin);
                return Ok($"{created} administrators created");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating new Administrator");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> UpdateAdminAsync(int id, AdministratorEntity updatedAdmin)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"Administrator with id {id} not found");

                var updated = await repo.UpdateAsync(id, updatedAdmin);
                return Ok($"{updated} administrators updated");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating Administrator with ID {AdminID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdminAsync(int id)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"Administrator with id {id} not found");

                var deleted = await repo.DeleteAsync(id);
                return Ok($"{deleted} administrators deleted");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting Administrator with ID {AdminID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
