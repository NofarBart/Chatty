using Microsoft.AspNetCore.Mvc;
using Chatty.Api.Services;
using ClearMash.Utils.DAL;
using Chatty.Api.Models;
namespace Chatty.Api.Controllers;
[ApiController]
[Route("[controller]")]
public class ReportsController : ControllerBase
{
    private readonly DalSerivce _dalService;
    public ReportsController(DalSerivce dalService)
    {
        _dalService = dalService;
    }

    [HttpGet("statistics")]
    public IActionResult GetAverageMessageLengthPerHour()
    {
        try
        {
            List<HourAverage> stats = _dalService.GetAverageMessageLengthPerHour();
            if (stats == null)
            {
                return NotFound("No statistics found.");
            }
            return Ok(stats);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error in GetAverageMessageLengthPerHour: " + ex);
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }
}