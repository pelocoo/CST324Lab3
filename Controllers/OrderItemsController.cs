using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyGuitarShop.Common.Interfaces;
using MyGuitarShop.Common.DTOs;
using MyGuitarShop.Data.Ado.Entities;

namespace CST324Lab3MyGuitarShop.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController(
        ILogger<OrderItemsController> logger,
        IRepository<OrderItemEntity, int> repo
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var orderItems = await repo.GetAllAsync();
                return Ok(orderItems);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving OrderItems");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var orderItem = await repo.FindByIdAsync(id);
                if (orderItem == null)
                    return NotFound();

                return Ok(orderItem);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving OrderItem with ID {OrderItemID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderItemAsync(OrderItemEntity newOrderItem)
        {
            try
            {
                var numberCreated = await repo.InsertAsync(newOrderItem);
                return Ok($"{numberCreated} order items created");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating new OrderItem");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> UpdateOrderItemAsync(int id, OrderItemEntity updatedOrderItem)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"OrderItem with id {id} not found");

                var numberUpdated = await repo.UpdateAsync(id, updatedOrderItem);
                return Ok($"{numberUpdated} order items updated");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating OrderItem with ID {OrderItemID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItemAsync(int id)
        {
            try
            {
                if (await repo.FindByIdAsync(id) == null)
                    return NotFound($"OrderItem with id {id} not found");

                var numberDeleted = await repo.DeleteAsync(id);
                return Ok($"{numberDeleted} order items deleted");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting OrderItem with ID {OrderItemID}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
