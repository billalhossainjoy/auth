using Microsoft.EntityFrameworkCore;

namespace Auth.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
{
    public DbSet<User> Users { get; set; }
    
}