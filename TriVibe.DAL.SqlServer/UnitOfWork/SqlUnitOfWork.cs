using Microsoft.Extensions.Configuration;
using TriVibe.DAL.SqlServer.DbContexts;
using TriVibe.DAL.SqlServer.Repositories;
using TriVibe.Repository.Common;
using TriVibe.Repository.Repositories;
namespace TriVibe.DAL.SqlServer.UnitOfWork;

public class SqlUnitOfWork : IUnitOfWork
{
	private readonly string _connectionString;
	private readonly TriVibeDbContext _context;

	public SqlUnitOfWork(IConfiguration configuration,TriVibeDbContext context)
	{
		_connectionString = configuration.GetConnectionString("DefaultConnection");
		_context = context;
	}


	public SqlUserRepository _userRepository;
	public SqlRoomRepository _roomRepository;
	public SqlIFriendshipRepository _friendshipRepository;


	public IUserRepository Users => _userRepository ??= new SqlUserRepository(_connectionString, _context);
	public IRoomRepository Rooms => _roomRepository ??= new SqlRoomRepository(_connectionString, _context);
	public IFriendshipRepository Friendships => _friendshipRepository ??= new SqlIFriendshipRepository(_connectionString, _context);


	public async Task SaveChangeAsync()
	{
		await _context.SaveChangesAsync();
	}
}
