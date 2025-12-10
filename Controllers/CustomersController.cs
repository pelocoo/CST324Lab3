using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyGuitarShop.Common.Interfaces;
using MyGuitarShop.Common.DTOs;
using MyGuitarShop.Data.Ado.Entities;

namespace CST324Lab3MyGuitarShop.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController(
        ILogger<CustomersController> logger,
        IRepository<CustomerEntity, int> repo
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var customers = await repo.GetAllAsync();
                return Ok(customers);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Customers");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var customer = await repo.FindByIdAsync(id);
                if (customer == null)
                    return NotFound();

                return Ok(customer);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Customer with ID {CustomerID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomerAsync(CustomerEntity newCustomer)
        {
            try
            {
                var numberCreated = await repo.InsertAsync(newCustomer);
                return Ok($"{numberCreated} customers created");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating new Customer");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> UpdateCustomerAsync(int id, CustomerEntity updatedCustomer)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"Customer with id {id} not found");

                var numberUpdated = await repo.UpdateAsync(id, updatedCustomer);
                return Ok($"{numberUpdated} customers updated");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating Customer with ID {CustomerID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomerAsync(int id)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"Customer with id {id} not found");

                var numberDeleted = await repo.DeleteAsync(id);
                return Ok($"{numberDeleted} customers deleted");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting Customer with ID {CustomerID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
