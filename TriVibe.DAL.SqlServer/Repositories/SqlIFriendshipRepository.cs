using Microsoft.EntityFrameworkCore;

using TriVibe.DAL.SqlServer.DbContexts;
using TriVibe.Domain.Entities.Concretes;
using TriVibe.Domain.Entities.DTOs;
using TriVibe.Repository.Repositories;

namespace TriVibe.DAL.SqlServer.Repositories;

public class SqlIFriendshipRepository : SqlBaseRepository, IFriendshipRepository
{
	public SqlIFriendshipRepository(string connectionString, TriVibeDbContext dbContext) : base(connectionString, dbContext)
	{
	}
	public async Task<List<FriendDTO>> GetAllFriendsAsync(Guid userId)
	{
		return await _dbContext.Friendships
			.Where(f => f.UserId == userId || f.FriendId == userId)
			.Select(f => f.UserId == userId
				? new FriendDTO
				{
					Id = f.FriendId,
					UserName = _dbContext.Users
						.Where(u => u.Id == f.FriendId)
						.Select(u => u.UserName)
						.FirstOrDefault(),
					Gender = _dbContext.Users
						.Where(u => u.Id == f.FriendId)
						.Select(u => u.Gender)
						.FirstOrDefault()
				}
				: new FriendDTO
				{
					Id = f.UserId,
					UserName = _dbContext.Users
						.Where(u => u.Id == f.UserId)
						.Select(u => u.UserName)
						.FirstOrDefault(),
					Gender = _dbContext.Users
						.Where(u => u.Id == f.UserId)
						.Select(u => u.Gender)
						.FirstOrDefault()
				})
			.ToListAsync();
	}
	public async Task<List<FriendDTO>> GetFriendsAsync(Guid userId)
	{
		var friendships = await _dbContext.Friendships
		.Where(f => f.UserId == userId || f.FriendId == userId)
		.ToListAsync();

		// bütün dost Id-lərini tapırıq
		var friendIds = friendships
			.Select(f => f.UserId == userId ? f.FriendId : f.UserId)
			.ToList();

		// dostları Users cədvəlindən çəkirik
		var friends = await _dbContext.Users
			.Where(u => friendIds.Contains(u.Id))
			.Select(u => new FriendDTO
			{
				Id = u.Id,
				UserName = u.UserName,
				Gender = u.Gender
			})
			.ToListAsync();

		return friends;
	}

	public async Task SendFriendRequestAsync(Guid senderId, string receiverUserName)
	{
		var receiver = await _dbContext.Users
			.FirstOrDefaultAsync(u => u.UserName == receiverUserName);

		if (receiver == null)
			throw new Exception("Receiver user not found.");

		// yoxla ki, artıq sorğu göndərilibmi
		bool alreadyExists = await _dbContext.FriendRequests.AnyAsync(fr =>
			fr.UserId == senderId && fr.FriendUserName == receiverUserName);

		if (alreadyExists)
			throw new Exception("Friend request already sent.");

		var request = new FriendRequest
		{
			UserId = senderId,
			FriendUserName = receiverUserName,
			IsAccepted = false
		};

		await _dbContext.FriendRequests.AddAsync(request);
		await _dbContext.SaveChangesAsync();
	}

	public async Task AcceptFriendRequestAsync(Guid requestId)
	{
		var request = await _dbContext.FriendRequests
			.FirstOrDefaultAsync(fr => fr.Id == requestId);

		if (request == null)
			throw new Exception("Friend request not found.");

		if (request.IsAccepted)
			throw new Exception("This friend request has already been accepted.");

		// qəbul edən user tapılır
		var receiver = await _dbContext.Users
			.FirstOrDefaultAsync(u => u.UserName == request.FriendUserName);

		if (receiver == null)
			throw new Exception("Receiver user not found.");

		// göndərən user tapılır
		var sender = await _dbContext.Users
			.FirstOrDefaultAsync(u => u.Id == request.UserId);

		if (sender == null)
			throw new Exception("Sender user not found.");

		// dostluq əlaqəsini yarat
		var friendship = new Friendship
		{
			UserId = sender.Id,
			FriendId = receiver.Id
		};

		// eyni dostluq artıq varsa təkrar əlavə etmə
		bool alreadyFriends = await _dbContext.Friendships.AnyAsync(f =>
			(f.UserId == sender.Id && f.FriendId == receiver.Id) ||
			(f.UserId == receiver.Id && f.FriendId == sender.Id));

		if (alreadyFriends)
			throw new Exception("Users are already friends.");

		request.IsAccepted = true;

		await _dbContext.Friendships.AddAsync(friendship);
		_dbContext.FriendRequests.Remove(request); // artıq lazım deyil
		await _dbContext.SaveChangesAsync();
	}


	public async Task RejectFriendRequestAsync(Guid requestId)
	{
		var request = await _dbContext.FriendRequests.FindAsync(requestId);

		if (request == null)
			throw new Exception("Friend request not found.");

		_dbContext.FriendRequests.Remove(request);
		await _dbContext.SaveChangesAsync();
	}

	public async Task<IEnumerable<FriendRequest>> GetPendingRequestsAsync(Guid userId)
	{
		var user = await _dbContext.Users.FindAsync(userId);
		if (user == null)
			throw new Exception("User not found.");

		// Bu user-ə göndərilmiş, hələ qəbul edilməmiş sorğuları tap
		return await _dbContext.FriendRequests
			.Where(fr => fr.FriendUserName == user.UserName && !fr.IsAccepted)
			.Include(fr => fr.User)
			.ToListAsync();
	}
}
