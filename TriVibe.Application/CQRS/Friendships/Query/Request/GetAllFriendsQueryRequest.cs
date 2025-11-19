using MediatR;
using TriVibe.Application.CQRS.Friendships.Query.Response;
using TriVibe.Common.GlobalResponse.Generics;

namespace TriVibe.Application.CQRS.Friendships.Query.Request;

public class GetAllFriendsQueryRequest:IRequest<Pagination<GetAllFriendsQueryResponse>>
{
	public Guid UserId { get; set; }
	public int PageNumber { get; set; } = 1;
	public int PageSize { get; set; } = 10;
}
