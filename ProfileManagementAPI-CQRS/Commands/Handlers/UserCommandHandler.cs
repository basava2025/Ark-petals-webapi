using Microsoft.EntityFrameworkCore;
using ProfileManagementAPI_CQRS.Commands.Models;
using ProfileManagementAPI_CQRS.Data;
using ProfileManagementAPI_CQRS.Models;

namespace ProfileManagementAPI_CQRS.Commands.Handlers
{
    public class UserCommandHandler : IUserCommandHandler
    {
        private readonly AppDbContext _context;

        public UserCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        // -------------------------------------------------
        // ✅ CREATE USER
        // -------------------------------------------------
        public async Task<CommandResult> HandleAsync(CreateUserCommand command)
        {
            try
            {
                if (await _context.Users.AnyAsync(u => u.Email == command.Email))
                    return CommandResult.FailureResult("UserCreateFailed");

                if (await _context.Users.AnyAsync(u => u.Username == command.Username))
                    return CommandResult.FailureResult("UserCreateFailed");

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

                return CommandResult.SuccessResult("UserCreated", userData, user.UserId);
            }
            catch
            {
                return CommandResult.FailureResult("UserCreateFailed");
            }
        }

        // -------------------------------------------------
        // ✅ UPDATE USER
        // -------------------------------------------------
        public async Task<CommandResult> HandleAsync(UpdateUserCommand command)
        {
            try
            {
                var user = await _context.Users.FindAsync(command.UserId);

                if (user == null)
                    return CommandResult.FailureResult("UserNotFound");

                if (await _context.Users.AnyAsync(u => u.Email == command.Email && u.UserId != command.UserId))
                    return CommandResult.FailureResult("UserUpdateFailed");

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

                return CommandResult.SuccessResult("UserUpdated", userData);
            }
            catch
            {
                return CommandResult.FailureResult("UserUpdateFailed");
            }
        }

        // -------------------------------------------------
        // ✅ DELETE USER
        // -------------------------------------------------
        public async Task<CommandResult> HandleAsync(DeleteUserCommand command)
        {
            try
            {
                var user = await _context.Users.FindAsync(command.UserId);

                if (user == null)
                    return CommandResult.FailureResult("UserNotFound");

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return CommandResult.SuccessResult("UserDeleted");
            }
            catch
            {
                // ✅ FIXED: correct delete failure key
                return CommandResult.FailureResult("UserDeleteFailed");
            }
        }

        // -------------------------------------------------
        // ✅ CHANGE PASSWORD
        // -------------------------------------------------
        public async Task<CommandResult> HandleAsync(ChangePasswordCommand command)
        {
            try
            {
                var user = await _context.Users.FindAsync(command.UserId);

                if (user == null)
                    return CommandResult.FailureResult("UserNotFound");

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(command.NewPassword);
                await _context.SaveChangesAsync();

                return CommandResult.SuccessResult("PasswordChanged");
            }
            catch
            {
                return CommandResult.FailureResult("PasswordChangeFailed");
            }
        }
    }
}
