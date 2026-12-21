using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web.JobTracker.Models;


namespace Web.JobTracker.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
   {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } 

        public DbSet<JobApplication> JobApplications { get; set; }


    }
}
