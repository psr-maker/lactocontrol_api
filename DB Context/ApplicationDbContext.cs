using Microsoft.EntityFrameworkCore;
using static LactoSurControl_web.Models.LsControl;

namespace LactoSurControl_web.DB_Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Otp> Otp { get; set; }
        public DbSet<DealerchangeHistory> DealerchangeHistory { get; set; }


    }
}