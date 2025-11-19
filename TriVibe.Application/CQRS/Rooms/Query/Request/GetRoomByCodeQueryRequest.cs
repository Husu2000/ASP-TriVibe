using MediatR;
using TriVibe.Application.CQRS.Rooms.Query.Response;
using TriVibe.Common.GlobalResponse.Generics;

namespace TriVibe.Application.CQRS.Rooms.Query.Request;

public class GetRoomByCodeQueryRequest : IRequest<ResponseModel<GetRoomByCodeQueryResponse>>
{
 public string RoomCode { get; set; }
}
