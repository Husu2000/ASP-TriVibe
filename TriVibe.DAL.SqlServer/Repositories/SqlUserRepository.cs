using Microsoft.EntityFrameworkCore;

using TriVibe.DAL.SqlServer.DbContexts;
using TriVibe.Domain.Entities.Concretes;
using TriVibe.Domain.Entities.DTOs;
using TriVibe.Repository.Repositories;
namespace TriVibe.DAL.SqlServer.Repositories;

public class SqlUserRepository : SqlBaseRepository, IUserRepository
{
	public SqlUserRepository(string connectionString, TriVibeDbContext dbContext) : base(connectionString, dbContext)
	{
	}

	public async Task AddFriendAsync(Guid userId, Guid friendId)
	{
		bool exists = await _dbContext.Friendships
			.AnyAsync(f => (f.UserId == userId && f.FriendId == friendId)
						|| (f.UserId == friendId && f.FriendId == userId));

		if (exists)
			return;

		var friendship = new Friendship
		{
			Id = Guid.NewGuid(),
			UserId = userId,
			FriendId = friendId,
			CreatedAt = DateTime.UtcNow
		};

		await _dbContext.Friendships.AddAsync(friendship);
		await _dbContext.SaveChangesAsync();
	}



	public async Task DeleteAsync(Guid id)
	{
		var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted == false);
		if (user != null)
		{
			user.IsDeleted = true;
			user.DeletedDate = DateTime.UtcNow;
			_dbContext.Users.Update(user);
		}
	}

	public Task<User?> GetByIdAsync(Guid id)
	{
		var user = _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted == false);
		return user;
	}


	public async Task<User?> GetByEmailAsync(string email)
	{
		var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsDeleted == false);
		return user;
	}

	public async Task RegisterAsync(User user)
	{
		await _dbContext.Users.AddAsync(user);
	}

	public async Task RemoveFriendAsync(Guid userId, Guid friendId)
	{
		// Remove any friendship records between the two users (both directions)
		var friendships = await _dbContext.Friendships
			.Where(f => (f.UserId == userId && f.FriendId == friendId) || (f.UserId == friendId && f.FriendId == userId))
			.ToListAsync();

		if (friendships.Any())
		{
			_dbContext.Friendships.RemoveRange(friendships);
		}
	}

	public async Task UpdateAsync(User user)
	{
		var existingUser = await _dbContext.Users
			.AsNoTracking()
			.FirstOrDefaultAsync(u => u.Id == user.Id);

		if (existingUser == null)
			throw new Exception("User not found");

		user.UpdatedDate = DateTime.Now;

		user.Friendships = existingUser.Friendships;

		_dbContext.Users.Update(user);
	}

	public async Task<List<User>> GetAllAsync()
	{
		var users = await _dbContext.Users.Where(u => u.IsDeleted == false).ToListAsync();
		return users;
	}


}
