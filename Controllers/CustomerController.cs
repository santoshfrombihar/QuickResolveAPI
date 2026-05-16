using Microsoft.AspNetCore.Mvc;
using QuickResolveAPI.DTO;
using QuickResolveAPI.Models;
using QuickResolveAPI.Models.Db;

namespace QuickResolveAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CustomerController : ControllerBase
    {
        private readonly QuickResolveDb _context;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(QuickResolveDb context, ILogger<CustomerController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all customers
        /// </summary>
        /// <returns>List of all customers</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<CustomerResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllCustomers()
        {
            try
            {
                var customers = await Task.FromResult(_context.Customers.ToList());

                var response = customers.Select(c => new CustomerResponseDto
                {
                    Id = c.Id,
                    SessionId = c.SessionId,
                    Name = c.Name ?? "Anonymous",
                    Email = c.Email ?? "N/A",
                    CreatedAt = c.CreatedAt,
                    ConversationCount = c.Conversations?.Count ?? 0
                }).ToList();

                _logger.LogInformation("Retrieved {Count} customers", response.Count);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customers");
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to retrieve customers" }
                });
            }
        }

        /// <summary>
        /// Get customer by ID
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <returns>Customer details</returns>
        [HttpGet("{customerId}")]
        [ProducesResponseType(typeof(CustomerResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCustomerById(int customerId)
        {
            try
            {
                if (customerId <= 0)
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Invalid customer ID",
                        Errors = new List<string> { "Customer ID must be greater than 0" }
                    });
                }

                var customer = await Task.FromResult(_context.Customers.FirstOrDefault(c => c.Id == customerId));

                if (customer == null)
                {
                    return NotFound(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Customer not found",
                        Errors = new List<string> { $"No customer found with ID: {customerId}" }
                    });
                }

                var response = new CustomerResponseDto
                {
                    Id = customer.Id,
                    SessionId = customer.SessionId,
                    Name = customer.Name ?? "Anonymous",
                    Email = customer.Email ?? "N/A",
                    CreatedAt = customer.CreatedAt,
                    ConversationCount = customer.Conversations?.Count ?? 0
                };

                _logger.LogInformation("Retrieved customer: {CustomerId}", customerId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customer: {CustomerId}", customerId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to retrieve customer" }
                });
            }
        }

        /// <summary>
        /// Create or update customer
        /// </summary>
        /// <param name="customerDto">Customer details</param>
        /// <returns>Customer response</returns>
        [HttpPost]
        [ProducesResponseType(typeof(CustomerResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto customerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ErrorResponseDto
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList()
                });
            }

            try
            {
                var customer = new Customer
                {
                    SessionId = customerDto.SessionId ?? Guid.NewGuid().ToString(),
                    Name = customerDto.Name,
                    Email = customerDto.Email,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                var response = new CustomerResponseDto
                {
                    Id = customer.Id,
                    SessionId = customer.SessionId,
                    Name = customer.Name ?? "Anonymous",
                    Email = customer.Email ?? "N/A",
                    CreatedAt = customer.CreatedAt,
                    ConversationCount = 0
                };

                _logger.LogInformation("Customer created: {CustomerId}", customer.Id);
                return CreatedAtAction(nameof(GetCustomerById), new { customerId = customer.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer");
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to create customer" }
                });
            }
        }

        /// <summary>
        /// Update customer
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <param name="updateDto">Update details</param>
        /// <returns>Updated customer</returns>
        [HttpPut("{customerId}")]
        [ProducesResponseType(typeof(CustomerResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCustomer(int customerId, [FromBody] UpdateCustomerDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ErrorResponseDto
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList()
                });
            }

            try
            {
                var customer = _context.Customers.FirstOrDefault(c => c.Id == customerId);

                if (customer == null)
                {
                    return NotFound(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Customer not found",
                        Errors = new List<string> { $"No customer found with ID: {customerId}" }
                    });
                }

                if (!string.IsNullOrWhiteSpace(updateDto.Name))
                    customer.Name = updateDto.Name;

                if (!string.IsNullOrWhiteSpace(updateDto.Email))
                    customer.Email = updateDto.Email;

                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();

                var response = new CustomerResponseDto
                {
                    Id = customer.Id,
                    SessionId = customer.SessionId,
                    Name = customer.Name ?? "Anonymous",
                    Email = customer.Email ?? "N/A",
                    CreatedAt = customer.CreatedAt,
                    ConversationCount = customer.Conversations?.Count ?? 0
                };

                _logger.LogInformation("Customer updated: {CustomerId}", customerId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer: {CustomerId}", customerId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to update customer" }
                });
            }
        }

        /// <summary>
        /// Delete customer
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <returns>Deletion confirmation</returns>
        [HttpDelete("{customerId}")]
        [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCustomer(int customerId)
        {
            try
            {
                var customer = _context.Customers.FirstOrDefault(c => c.Id == customerId);

                if (customer == null)
                {
                    return NotFound(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Customer not found",
                        Errors = new List<string> { $"No customer found with ID: {customerId}" }
                    });
                }

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Customer deleted: {CustomerId}", customerId);
                return Ok(new MessageResponseDto
                {
                    Success = true,
                    Message = $"Customer {customerId} deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer: {CustomerId}", customerId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to delete customer" }
                });
            }
        }
    }
}