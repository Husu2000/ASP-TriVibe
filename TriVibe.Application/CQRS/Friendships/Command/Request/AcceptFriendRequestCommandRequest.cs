using MediatR;
using TriVibe.Application.CQRS.Friendships.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;

namespace TriVibe.Application.CQRS.Friendships.Command.Request;

public class AcceptFriendRequestCommandRequest:IRequest<ResponseModel<AcceptFriendRequestCommandResponse>> 
{
	public Guid RequestId { get; set; }
}
