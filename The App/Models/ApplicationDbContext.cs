namespace The_App.Models
{
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // FIRST REQUIREMENT: Guarantee E-mail uniqueness in storage
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // note: Indexing LastLoginTime ensures the "Sorting" requirement is fast
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.LastLoginTime);
        }
    }
}
