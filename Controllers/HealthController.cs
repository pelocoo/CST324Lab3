using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using MyGuitarShop.Data.Ado.Factories;
using MyGuitarShop.Data.EFCore.Data;

namespace CST324Lab3MyGuitarShop.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController(
        ILogger<HealthController> logger,
        SqlConnectionFactory sqlConnectionFactory,
        MyGuitarShopContext dbContext,
        IMongoClient mongoClient)
        : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok("Healthy");
            }
            catch (Exception ex)
            {
                logger.LogWarning("Health Check Failed unreasonably");
                return StatusCode(503, "Unhealthy");
            }
        }
        [HttpGet("db/ado")]
        public IActionResult GetDbHealth()
        {
            try
            {
                using var connection = sqlConnectionFactory.OpenSqlConnection();
                return Ok(new { Message = "Connection Successfu!", connection.Database});
            }
            catch (Exception ex)
            {
                logger.LogCritical("Database health check failed");
                return StatusCode(503, "Database Unhealthy");
            }
        }

        [HttpGet("db/efcore")]
        public async Task<IActionResult> GetDbContextHealthAsync()
        {
            try
            {
                if (!await dbContext.Database.CanConnectAsync())
                    throw new Exception("Cannot connect to EF Core Database via EFCore DbContext");

                return Ok(new { Message = "EF Core Database Connection Successfu!", dbContext.Database.GetDbConnection().Database });

            }
            catch (Exception)
            {
                logger.LogCritical("EF Core Database health check failed");
                return StatusCode(503, "Database Unhealthy via EFCore DbContext");
            }
        }


            [HttpGet("db/mongo")]
        public async Task<IActionResult> GetMongoHealthAsync()
        {
            try
            {
                var response = await mongoClient.ListDatabaseNamesAsync();
                    
                var databaseNames = await response.ToListAsync() ?? [];

                if (databaseNames.Count() == 0)
                {
                    throw new Exception("Cannot connect to Mongo Database");
                }

                return Ok(new { Message = "Mongo Connection Successfu!", databaseNames});
            }
            catch (Exception)
            {
                logger.LogCritical("Mongo Database health check failed");
                return StatusCode(503, "Mongo Database connection unsuccessful");
            }
        }
    }
}
