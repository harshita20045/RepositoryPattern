
using Microsoft.EntityFrameworkCore;
using RepositoryPattern.Domain.Entities;
using SingletonDemo.Domain.Entities;

namespace Ecommerce.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Student> Students { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}