using MediatR;
using TriVibe.Application.CQRS.Rooms.Query.Request;
using TriVibe.Application.CQRS.Rooms.Query.Response;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Repository.Common;

namespace TriVibe.Application.CQRS.Rooms.Query.Handler;

public class GetRoomByCodeQueryHandler : IRequestHandler<GetRoomByCodeQueryRequest, ResponseModel<GetRoomByCodeQueryResponse>>
{
 private readonly IUnitOfWork _unitOfWork;
 public GetRoomByCodeQueryHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ResponseModel<GetRoomByCodeQueryResponse>> Handle(GetRoomByCodeQueryRequest request, CancellationToken cancellationToken)
 {
 var room = await _unitOfWork.Rooms.GetByRoomCodeAsync(request.RoomCode) ?? throw new Exception("Room not found");
 var response = new GetRoomByCodeQueryResponse
 {
 Id = room.Id,
 Name = room.Name,
 RoomCode = room.RoomCode,
 Capacity = room.Capacity
 };
 return new ResponseModel<GetRoomByCodeQueryResponse>(response);
 }
}
