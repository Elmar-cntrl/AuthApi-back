using AuthApi.Data;
using AuthApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly AppDbContext _context;

    public LoginController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Login) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Login and password are required" });
        }

        var user = await _context.Users.FirstOrDefaultAsync(x =>
            x.Email == request.Login || x.Username == request.Login);

        if (user == null)
        {
            return BadRequest(new { message = "Invalid login or password" });
        }

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid)
        {
            return BadRequest(new { message = "Invalid login or password" });
        }

        return Ok(new
        {
            message = "Login successful",
            username = user.Username,
            email = user.Email
        });
    }
}