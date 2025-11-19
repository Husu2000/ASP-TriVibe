using MediatR;
using TriVibe.Application.CQRS.Users.Command.Request;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Repository.Common;

namespace TriVibe.Application.CQRS.Users.Handler.CommandHandler;

public class RemoveFriendCommandHandler : IRequestHandler<RemoveFriendCommandRequest, ResponseModel<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public RemoveFriendCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<ResponseModel<string>> Handle(RemoveFriendCommandRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.Users.RemoveFriendAsync(request.UserId, request.FriendId);
        await _unitOfWork.SaveChangeAsync();
        return new ResponseModel<string>("Friend removed");
    }
}
