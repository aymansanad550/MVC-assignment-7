using System.Reflection;
using GymManagementSystemG02.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Contexts
{
    // Session 07 - Identity: inheriting from IdentityDbContext<ApplicationUser> adds the
    // Identity tables (AspNetUsers, AspNetRoles, AspNetUserRoles, ...) to the same database
    // as Members, Trainers, Plans, Sessions and Memberships.
    public class GymDbContext : IdentityDbContext<ApplicationUser>
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Membership> Memberships { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // base first: IdentityDbContext maps the Identity tables (AspNetUsers, AspNetRoles, ...)
            // and gives IdentityUserLogin and friends their keys. Without it EF reports
            // "requires a primary key to be defined" for the Identity entities.
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
