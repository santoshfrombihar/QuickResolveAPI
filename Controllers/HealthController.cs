using Microsoft.AspNetCore.Mvc;
using QuickResolveAPI.DTO;

namespace QuickResolveAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class HealthController : ControllerBase
    {
        private readonly ILogger<HealthController> _logger;

        public HealthController(ILogger<HealthController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Check API health status
        /// </summary>
        /// <returns>Health status</returns>
        [HttpGet("status")]
        [ProducesResponseType(typeof(HealthStatusDto), StatusCodes.Status200OK)]
        public IActionResult GetHealthStatus()
        {
            try
            {
                var response = new HealthStatusDto
                {
                    Status = "Healthy",
                    Timestamp = DateTime.UtcNow,
                    Version = "1.0.0",
                    Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"
                };

                _logger.LogInformation("Health check successful");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in health check");
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Health check failed",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        /// <summary>
        /// Check API readiness
        /// </summary>
        /// <returns>Readiness status</returns>
        [HttpGet("ready")]
        [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
        public IActionResult GetReadiness()
        {
            return Ok(new MessageResponseDto
            {
                Success = true,
                Message = "API is ready to accept requests"
            });
        }
    }
}