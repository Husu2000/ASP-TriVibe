using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TriVibe.Common.Exceptions;
using TriVibe.DAL.SqlServer.DbContexts;
using TriVibe.Domain.Entities.Concretes;
using TriVibe.Repository.Repositories;
namespace TriVibe.DAL.SqlServer.Repositories;

public class SqlRoomRepository : SqlBaseRepository, IRoomRepository
{
	public SqlRoomRepository(string connectionString, TriVibeDbContext dbContext) : base(connectionString, dbContext)
	{
	}

	public async Task AddRoomAsync(Room room)
	{
		await _dbContext.Rooms.AddAsync(room);
    }

	public async Task DeleteRoomAsync(Guid id)
	{
		var room = await _dbContext.Rooms.FirstOrDefaultAsync(r => r.Id == id) ?? throw new NotFoundException("Room not found");
        if (room is not null)
		{
			room.IsDeleted = true;
			room.DeletedDate = DateTime.UtcNow;
            _dbContext.Rooms.Update(room);
        }
    }

	public Task<List<Room>> GetAllAsync(Guid id)
	{
		var rooms = _dbContext.Rooms.Where(r => r.RoomLeaderId == id && r.IsDeleted == false).ToListAsync();
        return rooms;
    }

	public Task<Room?> GetByRoomCodeAsync(string roomCode)
	{
		var room = _dbContext.Rooms.FirstOrDefaultAsync(r => r.RoomCode == roomCode && r.IsDeleted == false);
        return room;
    }

	public async Task InviteFriendAsync(Guid roomId, Guid friendId)
	{
		var room = await _dbContext.Rooms.Include(r => r.Users).FirstOrDefaultAsync(r => r.Id == roomId && r.IsDeleted == false);
        var friend = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == friendId && u.IsDeleted == false);
        if (room is not null && friend is not null)
        {
            room.Users.Add(friend);
            _dbContext.Rooms.Update(room);
        }
    }

	public async Task SaveChangeAsync()
	{
		await _dbContext.SaveChangesAsync();
    }

	public async Task UpdateRoomAsync(Room room)
	{
        var existingRoom= await _dbContext.Rooms.FirstOrDefaultAsync(r => r.Id == room.Id && !r.IsDeleted) ?? throw new Exception();
        existingRoom.Name = room.Name;
        existingRoom.Description = room.Description;
        existingRoom.VideoLink = room.VideoLink;
        existingRoom.RoomPassword = room.RoomPassword;
        existingRoom.Capacity = room.Capacity;
        existingRoom.Visibility = room.Visibility;
        existingRoom.RoomLeaderId = room.RoomLeaderId;
        existingRoom.UpdatedDate = DateTime.UtcNow;
        _dbContext.Rooms.Update(existingRoom);
    }

	public async Task<Room?> GetByIdAsync(Guid id)
	{
		return await _dbContext.Rooms.FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);
	}
}
