using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TriVibe.Application.CQRS.Auth.Command.Request;
using TriVibe.Application.CQRS.Users.Command.Request;
using Microsoft.AspNetCore.Authorization;

namespace TriVibeWebApi.Controllers
{
	[Route("api/[controller]/[action]")]
	[ApiController]
	[Authorize] // Require authentication by default
	public class UserController : BaseController
	{
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginUserCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegistrationUserCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommandRequest request)
        {
            return Ok(await Sender.Send(request));
		}

		[HttpPost]
		public async Task<IActionResult> RemoveFriend([FromBody] RemoveFriendCommandRequest request)
		{
			return Ok(await Sender.Send(request));
		}
	}
}
