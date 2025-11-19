using Microsoft.EntityFrameworkCore;

using TriVibe.Domain.Entities.Concretes;
namespace TriVibe.DAL.SqlServer.DbContexts;

public class TriVibeDbContext:DbContext
{
	public TriVibeDbContext(DbContextOptions<TriVibeDbContext> options):base(options)
	{
	}
	public DbSet<User> Users { get; set; }
	public DbSet<Room> Rooms { get; set; }
	public DbSet<FriendRequest> FriendRequests { get; set; }
	public DbSet<Friendship> Friendships { get; set; }
}
