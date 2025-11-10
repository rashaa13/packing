using Microsoft.EntityFrameworkCore;
using packing.Models;

namespace packing.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<JobApplication> JobApplications { get; set; }

        public DbSet<Product> Products { get; set; }
    }
}

