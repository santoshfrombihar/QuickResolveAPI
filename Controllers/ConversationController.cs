using Microsoft.AspNetCore.Mvc;
using QuickResolveAPI.DTO;
using QuickResolveAPI.Services.Interface;

namespace QuickResolveAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ConversationController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly IChatService _chatService;
        private readonly ILogger<ConversationController> _logger;

        public ConversationController(
            IAccountService accountService,
            IChatService chatService,
            ILogger<ConversationController> logger)
        {
            _accountService = accountService;
            _chatService = chatService;
            _logger = logger;
        }

        /// <summary>
        /// Get all active conversations for a shop
        /// </summary>
        /// <param name="accountId">Shop/Account ID</param>
        /// <returns>List of active conversations</returns>
        [HttpGet("account/{accountId}")]
        [ProducesResponseType(typeof(List<ConversationResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetActiveConversations(int accountId)
        {
            try
            {
                if (accountId <= 0)
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Invalid account ID",
                        Errors = new List<string> { "Account ID must be greater than 0" }
                    });
                }

                var conversations = await _accountService.GetAllActiveConversationsAsync(accountId);

                var response = conversations.Select(c => new ConversationResponseDto
                {
                    Id = c.Id,
                    CustomerName = c.Customer?.Name ?? "Anonymous",
                    CustomerEmail = c.Customer?.Email ?? "N/A",
                    IsActive = c.IsActive,
                    LastMessageAt = c.LastMessageAt,
                    MessageCount = c.Messages?.Count ?? 0
                }).ToList();

                _logger.LogInformation("Retrieved {Count} conversations for account: {AccountId}", 
                    response.Count, accountId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving conversations for account: {AccountId}", accountId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to retrieve conversations" }
                });
            }
        }

        /// <summary>
        /// Get or create conversation for a customer session
        /// </summary>
        /// <param name="sessionId">Customer session ID</param>
        /// <param name="apiKey">Shop API key</param>
        /// <returns>Conversation details</returns>
        [HttpPost("get-or-create")]
        [ProducesResponseType(typeof(ConversationResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOrCreateConversation([FromQuery] string sessionId, [FromQuery] Guid apiKey)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sessionId) || apiKey == Guid.Empty)
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = new List<string> { "SessionId and ApiKey are required" }
                    });
                }

                var isValidApiKey = await _accountService.IsApiKeyValidAsync(apiKey);
                if (!isValidApiKey)
                {
                    _logger.LogWarning("Invalid API key attempt: {ApiKey}", apiKey);
                    return Unauthorized(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Authentication failed",
                        Errors = new List<string> { "Invalid API key" }
                    });
                }

                var conversation = await _chatService.GetOrCreateConversationAsync(sessionId, apiKey);

                var response = new ConversationResponseDto
                {
                    Id = conversation.Id,
                    CustomerName = conversation.Customer?.Name ?? "Anonymous",
                    CustomerEmail = conversation.Customer?.Email ?? "N/A",
                    IsActive = conversation.IsActive,
                    LastMessageAt = conversation.LastMessageAt,
                    MessageCount = conversation.Messages?.Count ?? 0
                };

                _logger.LogInformation("Conversation created/retrieved for session: {SessionId}", sessionId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting or creating conversation for session: {SessionId}", sessionId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to create or retrieve conversation" }
                });
            }
        }

        /// <summary>
        /// Close a conversation
        /// </summary>
        /// <param name="conversationId">Conversation ID</param>
        /// <returns>Close confirmation</returns>
        [HttpPost("{conversationId}/close")]
        [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CloseConversation(int conversationId)
        {
            try
            {
                if (conversationId <= 0)
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Invalid conversation ID",
                        Errors = new List<string> { "Conversation ID must be greater than 0" }
                    });
                }

                var result = await _chatService.CloseConversationAsync(conversationId);

                if (!result)
                {
                    return NotFound(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Conversation not found",
                        Errors = new List<string> { $"No conversation found with ID: {conversationId}" }
                    });
                }

                _logger.LogInformation("Conversation closed: {ConversationId}", conversationId);
                return Ok(new MessageResponseDto
                {
                    Success = true,
                    Message = "Conversation closed successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing conversation: {ConversationId}", conversationId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to close conversation" }
                });
            }
        }
    }
}