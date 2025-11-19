using TriVibe.Repository.Repositories;

namespace TriVibe.Repository.Common;

public interface IUnitOfWork
{
    public IUserRepository Users { get; }
    public IRoomRepository Rooms { get; }
    public IFriendshipRepository Friendships { get; }
	Task SaveChangeAsync();
}
