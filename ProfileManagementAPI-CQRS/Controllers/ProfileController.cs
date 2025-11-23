using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProfileManagementAPI_CQRS.Commands.Handlers;
using ProfileManagementAPI_CQRS.Commands.Models;
using ProfileManagementAPI_CQRS.Queries.Handlers;
using ProfileManagementAPI_CQRS.Queries.Models;

namespace ProfileManagementAPI_CORS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IUserCommandHandler _commandHandler;
        private readonly IUserQueryHandler _queryHandler;

        public ProfileController(IUserCommandHandler commandHandler, IUserQueryHandler queryHandler)
        {
            _commandHandler = commandHandler;
            _queryHandler = queryHandler;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            var query = new GetAllUsersQuery();
            var result = await _queryHandler.HandleAsync(query);

            if (!result.Success)
                return BadRequest(new { error = result.Message });

            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetUser(int id)
        {
            var query = new GetUserByIdQuery { UserId = id };
            var result = await _queryHandler.HandleAsync(query);

            if (!result.Success)
                return NotFound(new { error = result.Message });

            return Ok(result.Data);
        }

        [HttpPost("add")]
        public async Task<ActionResult<object>> AddUser([FromBody] CreateUserCommand command)
        {
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return BadRequest(new { error = result.Message });

            return Ok(new
            {
                message = result.Message,
                user = result.Data
            });
        }

        [HttpPut("edit/{id}")]
        public async Task<IActionResult> EditUser(int id, [FromBody] UpdateUserCommand command)
        {
            command.UserId = id;
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return BadRequest(new { error = result.Message });

            return Ok(new
            {
                message = result.Message,
                user = result.Data
            });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var command = new DeleteUserCommand { UserId = id };
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return NotFound(new { error = result.Message });

            return Ok(new { message = result.Message });
        }

        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return NotFound(new { error = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}