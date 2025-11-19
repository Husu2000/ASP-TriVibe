using MediatR;
using TriVibe.Application.CQRS.Rooms.Command.Request;
using TriVibe.Application.CQRS.Rooms.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Domain.Entities.Concretes;
using TriVibe.Repository.Common;

namespace TriVibe.Application.CQRS.Rooms.Command.Handler;

public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommandRequest, ResponseModel<CreateRoomCommandResponse>>
{
 private readonly IUnitOfWork _unitOfWork;
 public CreateRoomCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ResponseModel<CreateRoomCommandResponse>> Handle(CreateRoomCommandRequest request, CancellationToken cancellationToken)
 {
 var room = new Room
 {
 Id = Guid.NewGuid(),
 Name = request.Name,
 Description = request.Description,
 VideoLink = request.VideoLink,
 RoomPassword = request.RoomPassword,
 RoomCode = Guid.NewGuid().ToString().Substring(0,6),
 Capacity = request.Capacity,
 Visibility = request.Visibility,
 RoomLeaderId = request.RoomLeaderId,
 CreatedDate = DateTime.UtcNow
 };
 await _unitOfWork.Rooms.AddRoomAsync(room);
 await _unitOfWork.SaveChangeAsync();
 var response = new CreateRoomCommandResponse { Id = room.Id, Name = room.Name };
 return new ResponseModel<CreateRoomCommandResponse>(response);
 }
}
