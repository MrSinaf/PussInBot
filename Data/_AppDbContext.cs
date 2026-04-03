using Microsoft.EntityFrameworkCore;

namespace PussInBot.Data;

public partial class AppDbContext
{
	public AppDbContext() { }
	
	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		var dbString = Environment.GetEnvironmentVariable("DB");
		if (dbString == null)
			throw new Exception("Missing 'DB' environment variable (╯▔皿▔)╯");
		
		optionsBuilder.UseMySql(dbString, ServerVersion.Parse("11.8.3-MariaDB"));
	}
}