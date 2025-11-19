namespace TriVibe.Application.CQRS.Friendships.Query.Response;

public class GetAllFriendsQueryResponse
{
	public Guid Id { get; set; }
	public string UserName { get; set; }
	public bool Gender { get; set; }
}

