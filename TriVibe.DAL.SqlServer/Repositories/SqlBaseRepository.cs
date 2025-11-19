	using TriVibe.DAL.SqlServer.DbContexts;
namespace TriVibe.DAL.SqlServer.Repositories;

public class SqlBaseRepository
{
	protected readonly string _connectionString;
	protected readonly TriVibeDbContext _dbContext;
	public SqlBaseRepository(string connectionString, TriVibeDbContext dbContext)
	{
		_connectionString = connectionString;
		_dbContext = dbContext;
	}
}
