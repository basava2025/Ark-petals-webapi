namespace ProfileManagementAPI_CQRS.Queries.Models
{
    public class QueryResult
    {
        public bool Success { get; set; }
        public object? Data { get; set; }
        public string? Error { get; set; }

        public static QueryResult SuccessResult(object data)
        {
            return new QueryResult
            {
                Success = true,
                Data = data,
                Error = null
            };
        }

        public static QueryResult FailureResult(string error)
        {
            return new QueryResult
            {
                Success = false,
                Data = null,
                Error = error
            };
        }
    }
}
