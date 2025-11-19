using MediatR;

using TriVibe.Application.CQRS.Friendships.Query.Request;
using TriVibe.Application.CQRS.Friendships.Query.Response;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Repository.Common;
namespace TriVibe.Application.CQRS.Friendships.Handler.QueryHandler;

public class GetAllFriendsQueryHandler : IRequestHandler<GetAllFriendsQueryRequest, Pagination<GetAllFriendsQueryResponse>>
{
	private readonly IUnitOfWork _unitOfWork;
	public GetAllFriendsQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}
	public async Task<Pagination<GetAllFriendsQueryResponse>> Handle(GetAllFriendsQueryRequest request, CancellationToken cancellationToken)
	{
		var allFriends = await _unitOfWork.Friendships.GetFriendsAsync(request.UserId);
		var pagedFriends = allFriends
			.Skip((request.PageNumber - 1) * request.PageSize)
			.Take(request.PageSize)
			.Select(f => new GetAllFriendsQueryResponse
			{
				Id = f.Id,
				UserName = f.UserName,
				Gender = f.Gender
			}
		);
		var response = new Pagination<GetAllFriendsQueryResponse>(pagedFriends.ToList(), request.PageNumber, request.PageSize, allFriends.Count());
		return response;
	}
}
