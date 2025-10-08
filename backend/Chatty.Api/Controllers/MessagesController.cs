using Microsoft.AspNetCore.Mvc;
using Chatty.Api.Services;
using ClearMash.Utils.DAL;
using Chatty.Api.Models;
namespace Chatty.Api.Controllers;
[ApiController]
[Route("[controller]")]
public class MessagesController : ControllerBase
{
    private readonly DalSerivce _dalService;

    public MessagesController(DalSerivce dalService)
    {
        _dalService = dalService;
    }

    [HttpGet("cache")]
    public IActionResult GetCachedMessages([FromQuery] int targetId, [FromQuery] int currentId)
    {
        int userAId = currentId;
        int userBId = targetId;
        try
        {
            List<Message> messages = _dalService.GetCachedMessages(userAId, userBId);
            if (messages == null)
            {
                return NotFound("No messages found.");
            }
            return Ok(messages);
        }
        catch (Exception ex)
        {
            // Log the exception (ex) as needed
            return StatusCode(500, $"An error occurred while retrieving cached messages: {ex.Message}");
        }
    }

    [HttpPost("send")]
    public IActionResult SendMessage([FromBody] SendMessageRequest request)
    {
        if (request.SenderID <= 0 || request.ReceiverID <= 0 || string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest("Invalid message data (sender/ receiverId/ content).");
        }
        try
        {
            _dalService.SendMessage(request.SenderID, request.ReceiverID, request.Content, request.ParentMessageID);
            return Ok("Message sent successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while sending the message: {ex.Message}");
        }
    }
}