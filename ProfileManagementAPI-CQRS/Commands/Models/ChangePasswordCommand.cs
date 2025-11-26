namespace ProfileManagementAPI_CQRS.Commands.Models
{
    public class ChangePasswordCommand
    {
        public int UserId { get; set; }
        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
