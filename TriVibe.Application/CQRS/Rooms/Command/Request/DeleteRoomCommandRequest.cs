using MediatR;
using TriVibe.Common.GlobalResponse.Generics;

namespace TriVibe.Application.CQRS.Rooms.Command.Request;

public class DeleteRoomCommandRequest : IRequest<ResponseModel<string>>
{
 public Guid Id { get; set; }
}
