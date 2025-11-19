using MediatR;

using Microsoft.Extensions.Configuration;

using System.Collections;

using TriVibe.Application.CQRS.Friendships.Command.Request;
using TriVibe.Application.CQRS.Friendships.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Domain.Entities.Concretes;
using TriVibe.Repository.Common;
namespace TriVibe.Application.CQRS.Friendships.Handler.CommandHandler;

public class SendFriendRequestCommandHandler : IRequestHandler<SendFriendRequestCommandRequest, ResponseModel<SendFriendRequestCommandResponse>>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IConfiguration configuration;
	public SendFriendRequestCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
	{
		_unitOfWork = unitOfWork;
		this.configuration = configuration;
	}

	public async Task<ResponseModel<SendFriendRequestCommandResponse>> Handle(SendFriendRequestCommandRequest request, CancellationToken cancellationToken)
	{
		var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);
		var friendUser = await _unitOfWork.Users.GetByIdAsync(request.FriendId);
		if (friendUser == null)
			throw new KeyNotFoundException("User not found.");

		await _unitOfWork.Friendships.SendFriendRequestAsync(request.UserId,friendUser.UserName);
		await _unitOfWork.SaveChangeAsync();

		var response = new SendFriendRequestCommandResponse
		{
			UserName = user.UserName,
			FriendName = friendUser.UserName,
		};
		return new ResponseModel<SendFriendRequestCommandResponse>(response);
	}
}
