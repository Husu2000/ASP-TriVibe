using MediatR;
using TriVibe.Application.CQRS.Friendships.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
namespace TriVibe.Application.CQRS.Friendships.Command.Request;

public class SendFriendRequestCommandRequest:IRequest<ResponseModel<SendFriendRequestCommandResponse>>
{
	public Guid UserId { get; set; }
	public Guid FriendId { get; set; }
}

