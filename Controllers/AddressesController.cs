using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyGuitarShop.Common.Interfaces;
using MyGuitarShop.Common.DTOs;
using MyGuitarShop.Data.Ado.Entities;

namespace CST324Lab3MyGuitarShop.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressesController(
        ILogger<AddressesController> logger,
        IRepository<AddressEntity, int> repo
        ) : ControllerBase
    {
        // GET: api/addresses
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var addresses = await repo.GetAllAsync();
                return Ok(addresses);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Addresses");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        // GET: api/addresses/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var address = await repo.FindByIdAsync(id);
                if (address == null)
                {
                    return NotFound();
                }
                return Ok(address);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Address with ID {AddressID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        // POST: api/addresses
        [HttpPost]
        public async Task<IActionResult> CreateAddressAsync(AddressEntity newAddress)
        {
            try
            {
                var numberCreated = await repo.InsertAsync(newAddress);
                return Ok($"{numberCreated} new addresses created");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error adding new address");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        // POST: api/addresses/5
        [HttpPost("{id}")]
        public async Task<IActionResult> UpdateAddressAsync(int id, AddressEntity updatedAddress)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                {
                    return NotFound($"Address with id {id} not found");
                }

                var numberUpdated = await repo.UpdateAsync(id, updatedAddress);
                return Ok($"{numberUpdated} addresses updated");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating address with ID {AddressID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        // DELETE: api/addresses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddressAsync(int id)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                {
                    return NotFound($"Address with id {id} not found");
                }

                var numberDeleted = await repo.DeleteAsync(id);
                return Ok($"{numberDeleted} addresses deleted");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting address with ID {AddressID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }
    }
}
