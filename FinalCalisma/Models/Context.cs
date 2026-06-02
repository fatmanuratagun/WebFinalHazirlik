using Microsoft.EntityFrameworkCore;

namespace FinalCalisma.Models
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-MDDJ8OV2;Database=Final;User ID=hikmet;Password=1;Trusted_Connection=True;TrustServerCertificate=True");
        }
        public DbSet<User> Users_ { get; set; }

    }
}
