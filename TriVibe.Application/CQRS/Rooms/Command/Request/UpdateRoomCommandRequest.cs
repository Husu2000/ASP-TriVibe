using MediatR;
using TriVibe.Application.CQRS.Rooms.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;

namespace TriVibe.Application.CQRS.Rooms.Command.Request;

public class UpdateRoomCommandRequest : IRequest<ResponseModel<CreateRoomCommandResponse>>
{
 public Guid Id { get; set; }
 public string Name { get; set; }
 public string Description { get; set; }
 public string VideoLink { get; set; }
 public string RoomPassword { get; set; }
 public int Capacity { get; set; }
 public bool Visibility { get; set; } = true;
 public Guid RoomLeaderId { get; set; }
}
