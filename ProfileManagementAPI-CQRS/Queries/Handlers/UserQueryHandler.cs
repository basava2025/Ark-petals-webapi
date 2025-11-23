using ProfileManagementAPI_CQRS.Queries.Models;
using ProfileManagementAPI_CQRS.Data;
using Microsoft.EntityFrameworkCore;

namespace ProfileManagementAPI_CQRS.Queries.Handlers
{
    public class UserQueryHandler : IUserQueryHandler
    {
        private readonly AppDbContext _context;

        public UserQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<QueryResult> HandleAsync(GetAllUsersQuery query)
        {
            try
            {
                var users = await _context.Users
                    .Select(u => new
                    {
                        u.UserId,
                        u.Name,
                        u.Age,
                        u.Email,
                        u.Username,
                        u.CreatedAt
                    })
                    .ToListAsync();

                return QueryResult.SuccessResult(users);
            }
            catch (Exception ex)
            {
                return QueryResult.FailureResult($"Error retrieving users: {ex.Message}");
            }
        }

        public async Task<QueryResult> HandleAsync(GetUserByIdQuery query)
        {
            try
            {
                var user = await _context.Users
                    .Where(u => u.UserId == query.UserId)
                    .Select(u => new
                    {
                        u.UserId,
                        u.Name,
                        u.Age,
                        u.Email,
                        u.Username,
                        u.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                    return QueryResult.FailureResult("User not found");

                return QueryResult.SuccessResult(user);
            }
            catch (Exception ex)
            {
                return QueryResult.FailureResult($"Error retrieving user: {ex.Message}");
            }
        }

        public async Task<QueryResult> HandleAsync(GetUserByEmailQuery query)
        {
            try
            {
                var user = await _context.Users
                    .Where(u => u.Email == query.Email)
                    .Select(u => new
                    {
                        u.UserId,
                        u.Name,
                        u.Age,
                        u.Email,
                        u.Username,
                        u.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                    return QueryResult.FailureResult("User not found");

                return QueryResult.SuccessResult(user);
            }
            catch (Exception ex)
            {
                return QueryResult.FailureResult($"Error retrieving user: {ex.Message}");
            }
        }

        public async Task<QueryResult> HandleAsync(GetUserByUsernameQuery query)
        {
            try
            {
                var user = await _context.Users
                    .Where(u => u.Username == query.Username)
                    .Select(u => new
                    {
                        u.UserId,
                        u.Name,
                        u.Age,
                        u.Email,
                        u.Username,
                        u.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                    return QueryResult.FailureResult("User not found");

                return QueryResult.SuccessResult(user);
            }
            catch (Exception ex)
            {
                return QueryResult.FailureResult($"Error retrieving user: {ex.Message}");
            }
        }
    }
}