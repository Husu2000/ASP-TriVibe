using MediatR;
using TriVibe.Application.CQRS.Rooms.Command.Request;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Repository.Common;

namespace TriVibe.Application.CQRS.Rooms.Command.Handler;

public class DeleteRoomCommandHandler : IRequestHandler<DeleteRoomCommandRequest, ResponseModel<string>>
{
 private readonly IUnitOfWork _unitOfWork;
 public DeleteRoomCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ResponseModel<string>> Handle(DeleteRoomCommandRequest request, CancellationToken cancellationToken)
 {
 await _unitOfWork.Rooms.DeleteRoomAsync(request.Id);
 await _unitOfWork.SaveChangeAsync();
 return new ResponseModel<string>("Room deleted");
 }
}
