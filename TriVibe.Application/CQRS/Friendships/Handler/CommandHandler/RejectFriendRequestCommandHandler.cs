using MediatR;

using Microsoft.Extensions.Configuration;

using TriVibe.Application.CQRS.Friendships.Command.Request;
using TriVibe.Application.CQRS.Friendships.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Repository.Common;
namespace TriVibe.Application.CQRS.Friendships.Handler.CommandHandler;

public class RejectFriendRequestCommandHandler : IRequestHandler<RejectFriendRequestCommandRequest, ResponseModel<RejectFriendRequestCommandResponse>>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IConfiguration configuration;

	public RejectFriendRequestCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
	{
		_unitOfWork = unitOfWork;
		this.configuration = configuration;
	}

	public async Task<ResponseModel<RejectFriendRequestCommandResponse>> Handle(RejectFriendRequestCommandRequest request, CancellationToken cancellationToken)
	{
		await _unitOfWork.Friendships.RejectFriendRequestAsync(request.RequestId);
		await _unitOfWork.SaveChangeAsync();
		var response = new RejectFriendRequestCommandResponse
		{
			Success = true,
		};
		return new ResponseModel<RejectFriendRequestCommandResponse>(response);
	}
}
