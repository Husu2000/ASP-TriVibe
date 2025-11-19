using MediatR;

using Microsoft.Extensions.Configuration;

using TriVibe.Application.CQRS.Friendships.Command.Request;
using TriVibe.Application.CQRS.Friendships.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Repository.Common;
namespace TriVibe.Application.CQRS.Friendships.Handler.CommandHandler;

public class AcceptFriendRequestCommandHandler : IRequestHandler<AcceptFriendRequestCommandRequest, ResponseModel<AcceptFriendRequestCommandResponse>>
{

	private readonly IUnitOfWork _unitOfWork;
	private readonly IConfiguration configuration;

	public AcceptFriendRequestCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
	{
		_unitOfWork = unitOfWork;
		this.configuration = configuration;
	}
	public async Task<ResponseModel<AcceptFriendRequestCommandResponse>> Handle(AcceptFriendRequestCommandRequest request, CancellationToken cancellationToken)
	{
		await _unitOfWork.Friendships.AcceptFriendRequestAsync(request.RequestId);
		await _unitOfWork.SaveChangeAsync();
		var response = new AcceptFriendRequestCommandResponse
		{
			Success = true,
		};
		return new ResponseModel<AcceptFriendRequestCommandResponse>(response);
	}
}
