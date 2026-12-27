using AnimalManagment.Domain.Entities;
using AnimalManagment.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AnimalManagment.Infrastructure.Data
{
    public class AnimalDbContext : IdentityDbContext<ApplicationUser>
    {
        public AnimalDbContext(DbContextOptions<AnimalDbContext> options)
            : base(options)
        {
        }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<EnumTranslation> EnumTranslations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Animal>()
                .Property(a => a.RowVersion)
                .IsRowVersion();

            modelBuilder.Entity<EnumTranslation>()
                .HasIndex(e => new { e.EnumKey, e.Value, e.LangCode })
                .IsUnique();

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AnimalDbContext).Assembly);
        }
    }
}
