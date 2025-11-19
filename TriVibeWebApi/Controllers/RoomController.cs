using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TriVibe.Application.CQRS.Rooms.Command.Request;
using TriVibe.Application.CQRS.Rooms.Query.Request;
using TriVibe.Domain.Entities.Enums;
using TriVibeWebApi.Constants;

namespace TriVibeWebApi.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
[Authorize(Roles = ($"{UserType.Admin}"))]
public class RoomController : BaseController
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] CreateRoomCommandRequest request)
    {
        return Ok(await Sender.Send(request));
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateRoomCommandRequest request)
    {
        return Ok(await Sender.Send(request));
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteRoomCommandRequest request)
    {
        return Ok(await Sender.Send(request));
    }

    [HttpGet]
    public async Task<IActionResult> GetByCode([FromQuery] GetRoomByCodeQueryRequest request)
    {
        return Ok(await Sender.Send(request));
    }
}
