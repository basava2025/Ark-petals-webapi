namespace ProfileManagementAPI_CQRS.Queries.Models
{
    public class GetAllUsersQuery { }

    public class GetUserByIdQuery
    {
        public int UserId { get; set; }
    }

    public class GetUserByEmailQuery
    {
        public string Email { get; set; } = string.Empty;
    }

    public class GetUserByUsernameQuery
    {
        public string Username { get; set; } = string.Empty;
    }
}