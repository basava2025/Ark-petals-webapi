using ProfileManagementAPI_CQRS.Commands.Models;
using ProfileManagementAPI_CQRS.Data;
using ProfileManagementAPI_CQRS.Models;
using Microsoft.EntityFrameworkCore;

namespace ProfileManagementAPI_CQRS.Commands.Handlers
{
    public class UserCommandHandler : IUserCommandHandler
    {
        private readonly AppDbContext _context;

        public UserCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult> HandleAsync(CreateUserCommand command)
        {
            try
            {
                if (await _context.Users.AnyAsync(u => u.Email == command.Email))
                    return CommandResult.FailureResult("Email already exists");

                if (await _context.Users.AnyAsync(u => u.Username == command.Username))
                    return CommandResult.FailureResult("Username already exists");

                var user = new User
                {
                    Name = command.Name,
                    Age = command.Age,
                    Email = command.Email,
                    Username = command.Username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(command.Password),
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var userData = new
                {
                    user.UserId,
                    user.Name,
                    user.Age,
                    user.Email,
                    user.Username,
                    user.CreatedAt
                };

                return CommandResult.SuccessResult("User created successfully", userData, user.UserId);
            }
            catch (Exception ex)
            {
                return CommandResult.FailureResult($"Error creating user: {ex.Message}");
            }
        }

        public async Task<CommandResult> HandleAsync(UpdateUserCommand command)
        {
            try
            {
                var user = await _context.Users.FindAsync(command.UserId);
                if (user == null)
                    return CommandResult.FailureResult("User not found");

                if (await _context.Users.AnyAsync(u => u.Email == command.Email && u.UserId != command.UserId))
                    return CommandResult.FailureResult("Email already exists");

                user.Name = command.Name;
                user.Age = command.Age;
                user.Email = command.Email;

                await _context.SaveChangesAsync();

                var userData = new
                {
                    user.UserId,
                    user.Name,
                    user.Age,
                    user.Email,
                    user.Username
                };

                return CommandResult.SuccessResult("User updated successfully", userData);
            }
            catch (Exception ex)
            {
                return CommandResult.FailureResult($"Error updating user: {ex.Message}");
            }
        }

        public async Task<CommandResult> HandleAsync(DeleteUserCommand command)
        {
            try
            {
                var user = await _context.Users.FindAsync(command.UserId);
                if (user == null)
                    return CommandResult.FailureResult("User not found");

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return CommandResult.SuccessResult("User deleted successfully");
            }
            catch (Exception ex)
            {
                return CommandResult.FailureResult($"Error deleting user: {ex.Message}");
            }
        }

        public async Task<CommandResult> HandleAsync(ChangePasswordCommand command)
        {
            try
            {
                var user = await _context.Users.FindAsync(command.UserId);
                if (user == null)
                    return CommandResult.FailureResult("User not found");

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(command.NewPassword);
                await _context.SaveChangesAsync();

                return CommandResult.SuccessResult("Password changed successfully");
            }
            catch (Exception ex)
            {
                return CommandResult.FailureResult($"Error changing password: {ex.Message}");
            }
        }
    }
}