using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PALearn.Models;

namespace PALearn.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<UserSubject> UserSubjects => Set<UserSubject>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);   // keep this line, Identity needs it
            builder.Entity<UserSubject>().HasKey(us => new { us.UserId, us.SubjectId });
        }
    }
}