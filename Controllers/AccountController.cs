using Microsoft.AspNetCore.Mvc;
using QuickResolveAPI.DTO;
using QuickResolveAPI.Models;
using QuickResolveAPI.Services.Interface;

namespace QuickResolveAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAccountService accountService, ILogger<AccountController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        /// <summary>
        /// Register a new shop
        /// </summary>
        /// <param name="registerDto">Shop registration details</param>
        /// <returns>Shop registration response with API key</returns>
        [HttpPost("register")]
        [ProducesResponseType(typeof(RegisterResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ErrorResponseDto
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                });
            }

            try
            {
                var newAccount = new Account
                {
                    Email = registerDto.Email,
                    ShopName = registerDto.ShopName
                };

                var registeredAccount = await _accountService.RegisterShopAsync(newAccount, registerDto.Password);

                if (registeredAccount == null)
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Registration failed",
                        Errors = new List<string> { "Email already exists or invalid data provided" }
                    });
                }

                var response = new RegisterResponseDto
                {
                    Id = registeredAccount.Id,
                    ShopName = registeredAccount.ShopName,
                    Email = registeredAccount.Email,
                    ApiKey = registeredAccount.ApiKey,
                    CreatedAt = DateTime.UtcNow,
                    Message = "Shop registered successfully"
                };

                _logger.LogInformation("Shop registered successfully: {Email}", registerDto.Email);
                return CreatedAtAction(nameof(Register), response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during shop registration for email: {Email}", registerDto.Email);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "An unexpected error occurred during registration" }
                });
            }
        }

        /// <summary>
        /// Login with email and password
        /// </summary>
        /// <param name="loginDto">Login credentials</param>
        /// <returns>Login response with shop details</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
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
                var account = await _accountService.AuthenticateAsync(loginDto.Email, loginDto.Password);

                if (account == null)
                {
                    _logger.LogWarning("Login attempt failed for email: {Email}", loginDto.Email);
                    return Unauthorized(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Authentication failed",
                        Errors = new List<string> { "Invalid email or password" }
                    });
                }

                var response = new LoginResponseDto
                {
                    Id = account.Id,
                    ShopName = account.ShopName,
                    Email = account.Email,
                    ApiKey = account.ApiKey,
                    Message = "Login successful"
                };

                _logger.LogInformation("Login successful for email: {Email}", loginDto.Email);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during login for email: {Email}", loginDto.Email);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "An unexpected error occurred during login" }
                });
            }
        }

        /// <summary>
        /// Update shop settings
        /// </summary>
        /// <param name="accountId">Account ID</param>
        /// <param name="updateDto">Shop update details</param>
        /// <returns>Update confirmation</returns>
        [HttpPut("{accountId}")]
        [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateShopSettings(int accountId, [FromBody] UpdateShopSettingsDto updateDto)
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
                var result = await _accountService.UpdateShopSettingsAsync(accountId, updateDto.ShopName);

                if (!result)
                {
                    return NotFound(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Account not found",
                        Errors = new List<string> { $"No account found with ID: {accountId}" }
                    });
                }

                _logger.LogInformation("Shop settings updated for account: {AccountId}", accountId);
                return Ok(new MessageResponseDto
                {
                    Success = true,
                    Message = "Shop settings updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating shop settings for account: {AccountId}", accountId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "An unexpected error occurred" }
                });
            }
        }
    }
}