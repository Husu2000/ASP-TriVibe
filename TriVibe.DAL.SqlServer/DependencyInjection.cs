using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TriVibe.DAL.SqlServer.DbContexts;
namespace TriVibe.DAL.SqlServer;

public static class DependencyInjection
{
	public static IServiceCollection AddSqlServerDalServices(this IServiceCollection services, string connectionString)
	{
		services.AddDbContext<TriVibeDbContext>(options => options.UseSqlServer(connectionString));
		return services;
	}
}
