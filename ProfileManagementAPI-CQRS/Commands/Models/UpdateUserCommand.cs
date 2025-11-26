namespace ProfileManagementAPI_CQRS.Commands.Models
{
    public class UpdateUserCommand
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}