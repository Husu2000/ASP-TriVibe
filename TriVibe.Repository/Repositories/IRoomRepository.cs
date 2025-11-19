using TriVibe.Domain.Entities.Concretes;
namespace TriVibe.Repository.Repositories;

public interface IRoomRepository
{
    public Task DeleteRoomAsync(Guid id);
    public Task UpdateRoomAsync(Room room);
    public Task AddRoomAsync(Room room);
    public Task InviteFriendAsync(Guid roomId, Guid friendId);
    public Task SaveChangeAsync();
    public Task<Room?> GetByRoomCodeAsync(string roomCode);
    public Task<List<Room>> GetAllAsync(Guid id);
    public Task<Room?> GetByIdAsync(Guid id);
}
