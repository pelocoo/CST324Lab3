using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyGuitarShop.Common.Interfaces;
using MyGuitarShop.Common.DTOs;
using MyGuitarShop.Data.Ado.Entities;

namespace CST324Lab3MyGuitarShop.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(
        ILogger<OrdersController> logger,
        IRepository<OrderEntity, int> repo
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var orders = await repo.GetAllAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Orders");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var order = await repo.FindByIdAsync(id);
                if (order == null)
                    return NotFound();

                return Ok(order);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving Order with ID {OrderID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderAsync(OrderEntity newOrder)
        {
            try
            {
                var numberCreated = await repo.InsertAsync(newOrder);
                return Ok($"{numberCreated} orders created");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating new Order");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> UpdateOrderAsync(int id, OrderEntity updatedOrder)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"Order with id {id} not found");

                var numberUpdated = await repo.UpdateAsync(id, updatedOrder);
                return Ok($"{numberUpdated} orders updated");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating Order with ID {OrderID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderAsync(int id)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"Order with id {id} not found");

                var numberDeleted = await repo.DeleteAsync(id);
                return Ok($"{numberDeleted} orders deleted");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting Order with ID {OrderID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
