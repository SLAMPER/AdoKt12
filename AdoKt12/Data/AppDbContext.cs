using Microsoft.EntityFrameworkCore;

namespace AdoKt12.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}

	public DbSet<UserEntity> Users { get; set; }
	public DbSet<UserProfileEntity> UserProfiles { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<UserEntity>()
			.HasOne(u => u.Profile)
			.WithOne(p => p.User)
			.HasForeignKey<UserProfileEntity>(p => p.FkUserId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
