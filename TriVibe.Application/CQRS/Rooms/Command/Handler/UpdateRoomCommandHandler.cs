using MediatR;
using TriVibe.Application.CQRS.Rooms.Command.Request;
using TriVibe.Application.CQRS.Rooms.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Domain.Entities.Concretes;
using TriVibe.Repository.Common;

namespace TriVibe.Application.CQRS.Rooms.Command.Handler;

public class UpdateRoomCommandHandler : IRequestHandler<UpdateRoomCommandRequest, ResponseModel<CreateRoomCommandResponse>>
{
 private readonly IUnitOfWork _unitOfWork;
 public UpdateRoomCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ResponseModel<CreateRoomCommandResponse>> Handle(UpdateRoomCommandRequest request, CancellationToken cancellationToken)
 {
 var room = await _unitOfWork.Rooms.GetByIdAsync(request.Id) ?? throw new Exception("Room not found");
 room.Name = request.Name;
 room.Description = request.Description;
 room.VideoLink = request.VideoLink;
 room.RoomPassword = request.RoomPassword;
 room.Capacity = request.Capacity;
 room.Visibility = request.Visibility;
 room.RoomLeaderId = request.RoomLeaderId;
 room.UpdatedDate = DateTime.UtcNow;
 await _unitOfWork.Rooms.UpdateRoomAsync(room);
 await _unitOfWork.SaveChangeAsync();
 return new ResponseModel<CreateRoomCommandResponse>(new CreateRoomCommandResponse { Id = room.Id, Name = room.Name });
 }
}
