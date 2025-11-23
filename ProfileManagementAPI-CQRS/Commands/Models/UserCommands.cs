namespace ProfileManagementAPI_CQRS.Commands.Models
{
    public class CreateUserCommand
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UpdateUserCommand
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
    }

    public class DeleteUserCommand
    {
        public int UserId { get; set; }
    }

    public class ChangePasswordCommand
    {
        public int UserId { get; set; }
        public string NewPassword { get; set; } = string.Empty;
    }
}