using Alunos.Plataforma.Domain.Entities.Authentications;
using Alunos.Plataforma.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;

namespace StudentManager.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<User> Users => Set<User>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                Password = "123456"
            }
        );
    }
}