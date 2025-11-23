using ProfileManagementAPI_CQRS.Queries.Models;

namespace ProfileManagementAPI_CQRS.Queries.Handlers
{
    public interface IUserQueryHandler
    {
        Task<QueryResult> HandleAsync(GetAllUsersQuery query);
        Task<QueryResult> HandleAsync(GetUserByIdQuery query);
        Task<QueryResult> HandleAsync(GetUserByEmailQuery query);
        Task<QueryResult> HandleAsync(GetUserByUsernameQuery query);
    }

    public class QueryResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }

        public static QueryResult SuccessResult(object? data, string message = "")
        {
            return new QueryResult { Success = true, Data = data, Message = message };
        }

        public static QueryResult FailureResult(string message)
        {
            return new QueryResult { Success = false, Message = message };
        }
    }
}