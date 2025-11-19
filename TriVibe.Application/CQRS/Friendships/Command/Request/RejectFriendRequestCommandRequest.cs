using MediatR;
using TriVibe.Application.CQRS.Friendships.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
namespace TriVibe.Application.CQRS.Friendships.Command.Request;

public class RejectFriendRequestCommandRequest:IRequest<ResponseModel<RejectFriendRequestCommandResponse>>
{
	public Guid RequestId { get; set; }
}
