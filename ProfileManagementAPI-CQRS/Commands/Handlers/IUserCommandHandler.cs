using ProfileManagementAPI_CQRS.Commands.Models;

namespace ProfileManagementAPI_CQRS.Commands.Handlers
{
    public interface IUserCommandHandler
    {
        Task<CommandResult> HandleAsync(CreateUserCommand command);
        Task<CommandResult> HandleAsync(UpdateUserCommand command);
        Task<CommandResult> HandleAsync(DeleteUserCommand command);
        Task<CommandResult> HandleAsync(ChangePasswordCommand command);
    }

    public class CommandResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
        public int? UserId { get; set; }

        public static CommandResult SuccessResult(string message, object? data = null, int? userId = null)
        {
            return new CommandResult { Success = true, Message = message, Data = data, UserId = userId };
        }

        public static CommandResult FailureResult(string message)
        {
            return new CommandResult { Success = false, Message = message };
        }
    }
}