using Microsoft.AspNetCore.Mvc;
using QuickResolveAPI.DTO;
using QuickResolveAPI.Services.Interface;

namespace QuickResolveAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MessageController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly ILogger<MessageController> _logger;

        public MessageController(IChatService chatService, ILogger<MessageController> logger)
        {
            _chatService = chatService;
            _logger = logger;
        }

        /// <summary>
        /// Get chat history for a conversation
        /// </summary>
        /// <param name="conversationId">Conversation ID</param>
        /// <returns>List of messages</returns>
        [HttpGet("conversation/{conversationId}")]
        [ProducesResponseType(typeof(List<MessageResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetChatHistory(int conversationId)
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

                var messages = await _chatService.GetChatHistoryAsync(conversationId);

                var response = messages.Select(m => new MessageResponseDto
                {
                    Id = m.Id,
                    ConversationId = m.ConversationId,
                    SenderType = m.SenderType,
                    Content = m.Content,
                    TimeStamp = m.TimeStamp,
                    IsRead = m.IsRead
                }).ToList();

                _logger.LogInformation("Retrieved {Count} messages for conversation: {ConversationId}", 
                    response.Count, conversationId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chat history for conversation: {ConversationId}", conversationId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to retrieve chat history" }
                });
            }
        }

        /// <summary>
        /// Save a new message
        /// </summary>
        /// <param name="conversationId">Conversation ID</param>
        /// <param name="sendMessageDto">Message details</param>
        /// <returns>Saved message</returns>
        [HttpPost("conversation/{conversationId}")]
        [ProducesResponseType(typeof(MessageDetailResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SendMessage(int conversationId, [FromBody] SendMessageDto sendMessageDto)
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
                if (conversationId <= 0)
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Success = false,
                        Message = "Invalid conversation ID",
                        Errors = new List<string> { "Conversation ID must be greater than 0" }
                    });
                }

                var message = await _chatService.SaveMessageAsync(
                    conversationId,
                    sendMessageDto.SenderType,
                    sendMessageDto.Content);

                var response = new MessageDetailResponseDto
                {
                    Id = message.Id,
                    ConversationId = message.ConversationId,
                    SenderType = message.SenderType,
                    Content = message.Content,
                    TimeStamp = message.TimeStamp,
                    IsRead = message.IsRead,
                    Message = "Message sent successfully"
                };

                _logger.LogInformation("Message saved for conversation: {ConversationId}", conversationId);
                return CreatedAtAction(nameof(SendMessage), new { conversationId }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving message for conversation: {ConversationId}", conversationId);
                return StatusCode(500, new ErrorResponseDto
                {
                    Success = false,
                    Message = "Internal server error occurred",
                    Errors = new List<string> { "Failed to save message" }
                });
            }
        }
    }
}