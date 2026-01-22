using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WebApplication_FInalExam.Models;

namespace WebApplication_FInalExam.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Profession> Professions { get; set; }
    }
}
