using ProfileManagementAPI_CQRS.Data;
using ProfileManagementAPI_CQRS.Models;
using ProfileManagementAPI_CQRS.Commands.Handlers;
using ProfileManagementAPI_CQRS.Commands.Models;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ProfileManagementAPI_CQRS.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly IUserCommandHandler _commandHandler;

        public AuthService(AppDbContext context, IConfiguration config, IUserCommandHandler commandHandler)
        {
            _context = context;
            _config = config;
            _commandHandler = commandHandler;
        }

        public async Task<(bool success, string message)> Register(User user)
        {
            var command = new CreateUserCommand
            {
                Name = user.Name,
                Age = user.Age,
                Email = user.Email,
                Username = user.Username,
                Password = user.PasswordHash
            };

            var result = await _commandHandler.HandleAsync(command);
            return (result.Success, result.Message);
        }

        public async Task<(bool success, object response)> Login(string emailOrUsername, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email == emailOrUsername || u.Username == emailOrUsername);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (false, new { error = "Invalid credentials" });

            var token = GenerateJwtToken(user);
            return (true, new
            {
                token = token,
                expires_in_seconds = 3600,
                user = new { user.UserId, user.Name, user.Email, user.Username }
            });
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyString = _config["Jwt:Key"] ?? "DefaultFallbackKeyMinimum32CharactersLong!";
            var key = Encoding.ASCII.GetBytes(keyString);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = DateTime.UtcNow.AddSeconds(3600),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}