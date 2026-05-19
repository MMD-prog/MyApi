using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly RabbitMqPublisher _publisher;

    public AuthController(
        IConfiguration config,
        RabbitMqPublisher publisher)
    {
        _config = config;
        _publisher = publisher;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        // NOTE: This is a hardcoded placeholder for learning purposes only.
        // In a real application, look up the user in the database and
        // verify their password using a hasher (e.g. BCrypt or ASP.NET PasswordHasher).
        if (dto.Username != "admin" || dto.Password != "123")
            return Unauthorized("Invalid credentials");

        var jwtSection = _config.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSection["Key"]);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, dto.Username),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(jwtSection["ExpireMinutes"] ?? "60")
            ),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            )
        );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        _publisher.SendMessage(
            "auth_queue",
            new
            {
                Event = "UserLoggedIn",
                Username = dto.Username,
                Time = DateTime.UtcNow
            }
        );

        return Ok(new TokenResponse { Token = jwt });
    }
}
