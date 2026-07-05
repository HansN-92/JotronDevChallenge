using Microsoft.EntityFrameworkCore;
using JotronDevChallenge.Models;

namespace JotronDevChallenge.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Certificate> Certificates { get; set; }
    }
}
