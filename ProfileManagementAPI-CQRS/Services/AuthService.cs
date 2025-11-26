using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProfileManagementAPI_CQRS.Data;
using ProfileManagementAPI_CQRS.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProfileManagementAPI_CQRS.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // REGISTER USER
        public async Task<(bool success, string message)> Register(RegisterRequest request)
        {
            var existing = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == request.Username || x.Email == request.Email);

            if (existing != null)
                return (false, "Username already exists");

            // hash password
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Name = request.Name,
                Age = request.Age,
                Email = request.Email,
                Username = request.Username,
                PasswordHash = hashedPassword,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, "User created successfully");
        }

        // LOGIN USER
        public async Task<(bool success, object response)> Login(string emailOrUsername, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Username == emailOrUsername || u.Email == emailOrUsername);

            if (user == null)
                return (false, new { error = "Invalid credentials" });

            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            if (!isPasswordCorrect)
                return (false, new { error = "Invalid credentials" });

            string token = GenerateJwtToken(user);

            return (true, new { token });
        }

        // JWT GENERATION
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
