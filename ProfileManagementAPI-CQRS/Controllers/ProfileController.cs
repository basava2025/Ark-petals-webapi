using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using ProfileManagementAPI_CQRS.Commands.Handlers;
using ProfileManagementAPI_CQRS.Commands.Models;
using ProfileManagementAPI_CQRS.Queries.Handlers;
using ProfileManagementAPI_CQRS.Queries.Models;
using ProfileManagementAPI_CQRS.Resources; // for SharedResource

namespace ProfileManagementAPI_CQRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IUserCommandHandler _commandHandler;
        private readonly IUserQueryHandler _queryHandler;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ProfileController(
            IUserCommandHandler commandHandler,
            IUserQueryHandler queryHandler,
            IStringLocalizer<SharedResource> localizer)
        {
            _commandHandler = commandHandler;
            _queryHandler = queryHandler;
            _localizer = localizer;
        }

        // -------------------------------------------------
        // GET ALL USERS
        // -------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            var query = new GetAllUsersQuery();
            var result = await _queryHandler.HandleAsync(query);

            if (!result.Success)
                return BadRequest(new { error = _localizer["UserListError"] });

            return Ok(result.Data);
        }

        // -------------------------------------------------
        // GET USER BY ID
        // -------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetUser(int id)
        {
            var query = new GetUserByIdQuery { UserId = id };
            var result = await _queryHandler.HandleAsync(query);

            if (!result.Success)
                return NotFound(new { error = _localizer["UserNotFound"] });

            return Ok(result.Data);
        }

        // -------------------------------------------------
        // ADD USER
        // -------------------------------------------------
        [HttpPost("add")]
        public async Task<ActionResult<object>> AddUser([FromBody] CreateUserCommand command)
        {
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return BadRequest(new { error = _localizer["UserCreateFailed"] });

            return Ok(new
            {
                message = _localizer["UserCreated"],
                user = result.Data
            });
        }

        // -------------------------------------------------
        // EDIT USER
        // -------------------------------------------------
        [HttpPut("edit/{id}")]
        public async Task<IActionResult> EditUser(int id, [FromBody] UpdateUserCommand command)
        {
            command.UserId = id;
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return BadRequest(new { error = _localizer["UserUpdateFailed"] });

            return Ok(new
            {
                message = _localizer["UserUpdated"],
                user = result.Data
            });
        }

        // -------------------------------------------------
        // DELETE USER
        // -------------------------------------------------
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var command = new DeleteUserCommand { UserId = id };
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return NotFound(new { error = _localizer["UserNotFound"] });

            return Ok(new { message = _localizer["UserDeleted"] });
        }

        // -------------------------------------------------
        // CHANGE PASSWORD
        // -------------------------------------------------
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return BadRequest(new { error = _localizer["PasswordChangeFailed"] });

            return Ok(new { message = _localizer["PasswordChanged"] });
        }
    }
}
