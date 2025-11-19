using TriVibe.Domain.Entities.Concretes;
using TriVibe.Domain.Entities.DTOs;
namespace TriVibe.Repository.Repositories;

public interface IFriendshipRepository
{
	Task<List<FriendDTO>> GetFriendsAsync(Guid userId);
	Task SendFriendRequestAsync(Guid senderId, string receiverUserName);
	Task AcceptFriendRequestAsync(Guid requestId);
	Task RejectFriendRequestAsync(Guid requestId);
	Task<IEnumerable<FriendRequest>> GetPendingRequestsAsync(Guid userId);
}
