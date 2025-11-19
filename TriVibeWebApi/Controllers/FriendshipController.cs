using Microsoft.AspNetCore.Mvc;

using TriVibe.Application.CQRS.Friendships.Command.Request;
using TriVibe.Application.CQRS.Friendships.Query.Request;

namespace TriVibeWebApi.Controllers
{
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class FriendshipController : BaseController
	{
		[HttpPost]
		public async Task<IActionResult> SendFriendRequest([FromBody] SendFriendRequestCommandRequest request)
		{
			return Ok(await Sender.Send(request));
		}

		[HttpPost]
		public async Task<IActionResult> AcceptFriendRequest([FromBody] AcceptFriendRequestCommandRequest request)
		{
			return Ok(await Sender.Send(request));
		}

		[HttpDelete]
		public async Task<IActionResult> RejectFriendRequest([FromBody] RejectFriendRequestCommandRequest request)
		{
			return Ok(await Sender.Send(request));
		}

		[HttpGet]
		public async Task<IActionResult> GetAllFriends([FromQuery] GetAllFriendsQueryRequest request)
		{
			return Ok(await Sender.Send(request));
		}
	}
}
