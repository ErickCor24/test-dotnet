using ApiAppMySQL.Core.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAppMySQL.Infrastructure
{
    public class MyDBContext : DbContext
    {

        //public DbSet
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<User> Users { get; set; }

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicle>(entity => entity.HasKey(e => e.Id));
            modelBuilder.Entity<User>(entity => entity.HasKey(e => e.Id));
        }

    }
}
