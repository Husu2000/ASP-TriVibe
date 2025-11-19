using MediatR;
using TriVibe.Common.GlobalResponse.Generics;

namespace TriVibe.Application.CQRS.Users.Command.Request;

public class RemoveFriendCommandRequest : IRequest<ResponseModel<string>>
{
 public Guid UserId { get; set; }
 public Guid FriendId { get; set; }
}
