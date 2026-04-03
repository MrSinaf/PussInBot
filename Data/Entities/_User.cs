namespace PussInBot.Data.Entities;

public partial class User
{
	public const int XP_PER_LEVEL = 6000;
	
	public uint Level => Xp / XP_PER_LEVEL;
	public uint LevelXp => Xp % XP_PER_LEVEL;
	
	public static async Task<User> GetInDB(ulong id)
	{
		await using var context = new AppDbContext();
		var user = await context.Users.FindAsync(id);
		if (user == null)
			context.Users.Add(user = new User { Id = id });
		
		await context.SaveChangesAsync();
		return user;
	}
}