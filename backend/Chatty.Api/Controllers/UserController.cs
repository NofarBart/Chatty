using Microsoft.AspNetCore.Mvc;
using Chatty.Api.Services;
using ClearMash.Utils.DAL;
using Chatty.Api.Models;
using BCrypt.Net;
using System.Linq;
namespace Chatty.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly DalSerivce _dalService;
    private const int MaxFailedAttempts = 3;
    private const int LockoutDurationMinutes = 5;

    public UserController(DalSerivce dalService)
    {
        _dalService = dalService;
    }


    [HttpPost("signup")]
    public IActionResult SignupUser([FromBody] SignupRequest request)
    {
        try
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var result = _dalService.SignupUserWithHash(
                request.Username, 
                request.Nickname, 
                hashedPassword
            );
            
            if (result == "UserExists")
            {
                return BadRequest("User already exists!");
            }

            return Ok("User signed up successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred during sign up: {ex.Message}");
        }

    }


    [HttpPost("login")]
    public IActionResult LoginUser([FromBody] LoginRequest request)
    {
        try
        {
            LoginDetails details = _dalService.GetLoginDetails(request.Username);

            if (details == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            // check Lockout, if it is not null and in the future (hasn't expired)
            if (details.LockoutUntil.HasValue && details.LockoutUntil.Value > DateTime.UtcNow)
            {
                return Unauthorized($"Account locked until: {details.LockoutUntil.Value.ToLocalTime()}");
            }

            // using BCrypt to verify the password
            bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, details.HashedPassword);

            // successful login
            if (passwordValid)
            {
                // reset failed attempts if there were any
                if (details.FailedLoginAttempts > 0)
                {
                    _dalService.UpdateLoginFailure(details.Username, 0, null);
                }

                // return user info without sensitive data
                var userResponse = new
                {
                    details.UserID,
                    details.Username,
                    details.Nickname
                };

                return Ok(userResponse);
            }
            else
            {
                // login failed - increment of failed attempts
                int newAttempts = details.FailedLoginAttempts + 1;
                DateTime? lockoutTime = null;

                // if reached max attempts, set lockout time
                if (newAttempts >= MaxFailedAttempts)
                {
                    lockoutTime = DateTime.UtcNow.AddMinutes(LockoutDurationMinutes);
                }

                _dalService.UpdateLoginFailure(details.Username, newAttempts, lockoutTime);

                // if account is now locked, inform user
                if (lockoutTime.HasValue)
                {
                    return Unauthorized($"Invalid credentials. Account locked for {LockoutDurationMinutes} minutes.");
                }

                return Unauthorized("Invalid username or password.");
            }
        }
        catch (Exception ex)
        {
            // Log the exception (ex) as needed
            return StatusCode(500, $"An error occurred during login: {ex.Message}");
        }
    }

    // GET: /user/list, using LINQ to sort by Nickname
    [HttpGet("list")]
    public IActionResult GetUsers()
    {
        try
        {
            List<User> users = _dalService.GetUsers();
            if (users != null && users.Count > 0)
            {
                var sortedUsers = users.OrderBy(u => u.Nickname).ToList();
                return Ok(sortedUsers);
            }
            else
            {
                return NotFound("No users found.");
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while retrieving users: {ex.Message}");
        }
    }
}


