using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using ProfileManagementAPI_CQRS.Data;
using ProfileManagementAPI_CQRS.Queries.Models;
using ProfileManagementAPI_CQRS.Resources;

namespace ProfileManagementAPI_CQRS.Queries.Handlers
{
    public class UserQueryHandler : IUserQueryHandler
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public UserQueryHandler(
            AppDbContext context,
            IMemoryCache cache,
            IStringLocalizer<SharedResource> localizer)
        {
            _context = context;
            _cache = cache;
            _localizer = localizer;
        }

        // GET ALL USERS
        public async Task<QueryResult> HandleAsync(GetAllUsersQuery query)
        {
            string cacheKey = "all_users";

            if (_cache.TryGetValue(cacheKey, out object? cachedUsers))
                return QueryResult.SuccessResult(cachedUsers);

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

            _cache.Set(cacheKey, users, TimeSpan.FromMinutes(5));

            return QueryResult.SuccessResult(users);
        }

        // GET USER BY ID
        public async Task<QueryResult> HandleAsync(GetUserByIdQuery query)
        {
            string cacheKey = $"user_{query.UserId}";

            if (_cache.TryGetValue(cacheKey, out object? cachedUser))
                return QueryResult.SuccessResult(cachedUser);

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
            {
                return QueryResult.FailureResult("UserNotFound"); // FIXED: Just key
            }

            _cache.Set(cacheKey, user, TimeSpan.FromMinutes(5));

            return QueryResult.SuccessResult(user);
        }

        // GET USER BY EMAIL
        public async Task<QueryResult> HandleAsync(GetUserByEmailQuery query)
        {
            string cacheKey = $"user_email_{query.Email}";

            if (_cache.TryGetValue(cacheKey, out object? cachedUser))
                return QueryResult.SuccessResult(cachedUser);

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
            {
                return QueryResult.FailureResult("UserNotFound"); // FIXED: Just key
            }

            _cache.Set(cacheKey, user, TimeSpan.FromMinutes(5));

            return QueryResult.SuccessResult(user);
        }

        // GET USER BY USERNAME
        public async Task<QueryResult> HandleAsync(GetUserByUsernameQuery query)
        {
            string cacheKey = $"user_username_{query.Username}";

            if (_cache.TryGetValue(cacheKey, out object? cachedUser))
                return QueryResult.SuccessResult(cachedUser);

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
            {
                return QueryResult.FailureResult("UserNotFound"); // FIXED: Just key
            }

            _cache.Set(cacheKey, user, TimeSpan.FromMinutes(5));

            return QueryResult.SuccessResult(user);
        }
    }
}