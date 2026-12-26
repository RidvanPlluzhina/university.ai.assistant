using Microsoft.EntityFrameworkCore;

namespace university.ai.assistant.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<User> User { get; set; }
    public DbSet<Role> Role { get; set; }
}
