using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AnimalManagment.Infrastructure.Data
{
    public class AnimalDbContextFactory
        : IDesignTimeDbContextFactory<AnimalDbContext>
    {
        public AnimalDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString =
                configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder =
                new DbContextOptionsBuilder<AnimalDbContext>();

            optionsBuilder.UseSqlServer(connectionString);

            return new AnimalDbContext(optionsBuilder.Options);
        }
    }
}