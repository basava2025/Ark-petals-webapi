using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using ProfileManagementAPI_CQRS.Commands.Handlers;
using ProfileManagementAPI_CQRS.Commands.Models;
using ProfileManagementAPI_CQRS.Queries.Handlers;
using ProfileManagementAPI_CQRS.Queries.Models;
using ProfileManagementAPI_CQRS.Resources;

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

        // GET ALL USERS
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var result = await _queryHandler.HandleAsync(new GetAllUsersQuery());

            if (!result.Success)
                return BadRequest(new { error = GetLocalizedMessage(result.Message) });

            return Ok(result.Data);
        }

        // GET USER BY ID + LANGUAGE HEADER
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(
            int id,
            [FromHeader(Name = "Accept-Language")] string? acceptLanguage
        )
        {
            var result = await _queryHandler.HandleAsync(new GetUserByIdQuery { UserId = id });

            if (!result.Success)
                return NotFound(new { error = GetLocalizedMessage(result.Message) });

            return Ok(result.Data);
        }

        // ADD USER
        [HttpPost("add")]
        public async Task<IActionResult> AddUser([FromBody] CreateUserCommand command)
        {
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return BadRequest(new { error = GetLocalizedMessage(result.Message) });

            return Ok(new
            {
                message = GetLocalizedMessage(result.Message),
                user = result.Data
            });
        }

        // UPDATE USER
        [HttpPut("edit/{id}")]
        public async Task<IActionResult> EditUser(int id, [FromBody] UpdateUserCommand command)
        {
            command.UserId = id;
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return BadRequest(new { error = GetLocalizedMessage(result.Message) });

            return Ok(new
            {
                message = GetLocalizedMessage(result.Message),
                user = result.Data
            });
        }

        // DELETE USER
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _commandHandler.HandleAsync(new DeleteUserCommand { UserId = id });

            if (!result.Success)
                return NotFound(new { error = GetLocalizedMessage(result.Message) });

            return Ok(new
            {
                message = GetLocalizedMessage(result.Message)
            });
        }

        // CHANGE PASSWORD
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            var result = await _commandHandler.HandleAsync(command);

            if (!result.Success)
                return BadRequest(new { error = GetLocalizedMessage(result.Message) });

            return Ok(new
            {
                message = GetLocalizedMessage(result.Message)
            });
        }

        // GLOBAL ERROR HANDLING TEST
        [HttpGet("error-test")]
        [AllowAnonymous]
        public IActionResult ErrorTest()
        {
            throw new Exception("GLOBAL ERROR HANDLING TEST");
        }

        // TEST LOCALIZATION
        [HttpGet("test-localization")]
        [AllowAnonymous]
        public IActionResult TestLocalization([FromHeader(Name = "Accept-Language")] string? lang = "en")
        {
            var testKeys = new[] { "UserNotFound", "UserCreated", "ServerError", "UserDeleteFailed" };
            var results = new Dictionary<string, string>();

            foreach (var key in testKeys)
            {
                results[key] = GetLocalizedMessage(key, lang);
            }

            return Ok(new
            {
                currentCulture = System.Globalization.CultureInfo.CurrentCulture.Name,
                currentUICulture = System.Globalization.CultureInfo.CurrentUICulture.Name,
                acceptLanguageHeader = lang,
                translations = results
            });
        }

        // HELPER METHOD: Get localized message or fallback to English
        private string GetLocalizedMessage(string key, string language = null)
        {
            // Hardcoded translations for all 4 languages
            var translations = new Dictionary<string, Dictionary<string, string>>
            {
                ["en"] = new()
                {
                    ["UserNotFound"] = "User not found",
                    ["UserCreated"] = "User created successfully",
                    ["UserDeleted"] = "User deleted successfully",
                    ["PasswordChanged"] = "Password changed successfully",
                    ["PasswordChangeFailed"] = "Password change failed",
                    ["UserCreateFailed"] = "User creation failed",
                    ["UserUpdateFailed"] = "User update failed",
                    ["UserDeleteFailed"] = "User deletion failed",
                    ["ServerError"] = "Server error occurred"
                },
                ["hi-IN"] = new()
                {
                    ["UserNotFound"] = "उपयोगकर्ता नहीं मिला",
                    ["UserCreated"] = "उपयोगकर्ता सफलतापूर्वक बनाया गया",
                    ["UserDeleted"] = "उपयोगकर्ता सफलतापूर्वक हटाया गया",
                    ["PasswordChanged"] = "पासवर्ड सफलतापूर्वक बदला गया",
                    ["PasswordChangeFailed"] = "पासवर्ड बदलने में विफल",
                    ["UserCreateFailed"] = "उपयोगकर्ता बनाने में विफल",
                    ["UserUpdateFailed"] = "उपयोगकर्ता अद्यतन विफल",
                    ["UserDeleteFailed"] = "उपयोगकर्ता हटाने में विफल",
                    ["ServerError"] = "सर्वर त्रुटि हुई"
                },
                ["kn-IN"] = new()
                {
                    ["UserNotFound"] = "ಬಳಕೆದಾರನು ಕಂಡುಬಂದಿಲ್ಲ",
                    ["UserCreated"] = "ಬಳಕೆದಾರನು ಯಶಸ್ವಿಯಾಗಿ ಸೃಷ್ಟಿಸಲ್ಪಟ್ಟನು",
                    ["UserDeleted"] = "ಬಳಕೆದಾರನು ಯಶಸ್ವಿಯಾಗಿ ಅಳಿಸಲ್ಪಟ್ಟನು",
                    ["PasswordChanged"] = "ಪಾಸ್ವರ್ಡ್ ಯಶಸ್ವಿಯಾಗಿ ಬದಲಾಯಿಸಲಾಗಿದೆ",
                    ["PasswordChangeFailed"] = "ಪಾಸ್ವರ್ಡ್ ಬದಲಾವಣೆ ವಿಫಲವಾಗಿದೆ",
                    ["UserCreateFailed"] = "ಬಳಕೆದಾರ ಸೃಷ್ಟಿಸಲು ವಿಫಲವಾಗಿದೆ",
                    ["UserUpdateFailed"] = "ಬಳಕೆದಾರ ನವೀಕರಣ ವಿಫಲವಾಗಿದೆ",
                    ["UserDeleteFailed"] = "ಬಳಕೆದಾರ ಅಳಿಸುವಿಕೆ ವಿಫಲವಾಗಿದೆ",
                    ["ServerError"] = "ಸರ್ವರ್ ದೋಷ ಸಂಭವಿಸಿದೆ"
                },
                ["te-IN"] = new()
                {
                    ["UserNotFound"] = "వినియోగదారు కనబడలేదు",
                    ["UserCreated"] = "వినియోగదారు విజయవంతంగా సృష్టించబడ్డాడు",
                    ["UserDeleted"] = "వినియోగదారు విజయవంతంగా తొలగించబడ్డాడు",
                    ["PasswordChanged"] = "పాస్‌వర్డ్ విజయవంతంగా మార్చబడింది",
                    ["PasswordChangeFailed"] = "పాస్‌వర్డ్ మార్చడం విఫలమైంది",
                    ["UserCreateFailed"] = "వినియోగదారుని సృష్టించడం విఫలమైంది",
                    ["UserUpdateFailed"] = "వినియోగదారు నవీకరణ విఫలమైంది",
                    ["UserDeleteFailed"] = "వినియోగదారుని తొలగించడం విఫలమైంది",
                    ["ServerError"] = "సర్వర్ లోపం సంభవించింది"
                }
            };

            // Get language from parameter or header
            var lang = language ?? HttpContext?.Request?.Headers["Accept-Language"].FirstOrDefault() ?? "en";

            // Clean language code (remove region if needed)
            if (lang.Contains('-'))
            {
                var parts = lang.Split('-');
                if (parts.Length > 0)
                {
                    // Try full code first (e.g., "hi-IN"), then language only (e.g., "hi")
                    if (translations.ContainsKey(lang))
                    {
                        if (translations[lang].ContainsKey(key))
                            return translations[lang][key];
                    }
                    else if (translations.ContainsKey(parts[0]))
                    {
                        if (translations[parts[0]].ContainsKey(key))
                            return translations[parts[0]][key];
                    }
                }
            }

            // Try exact match
            if (translations.ContainsKey(lang) && translations[lang].ContainsKey(key))
                return translations[lang][key];

            // Fallback to English
            return translations["en"][key] ?? key;
        }
    }
}