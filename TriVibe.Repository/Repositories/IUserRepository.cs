using TriVibe.Domain.Entities.Concretes;

namespace TriVibe.Repository.Repositories;

public interface IUserRepository
{
    public Task UpdateAsync(User user);
    public Task DeleteAsync(Guid id);
    public Task RegisterAsync(User user);
    public Task AddFriendAsync(Guid userId, Guid friendId);
    public Task RemoveFriendAsync(Guid userId, Guid friendId);
    public Task<User?> GetByEmailAsync(string email);
	public Task<User?> GetByIdAsync(Guid id);
    public Task<List<User>> GetAllAsync();
}
