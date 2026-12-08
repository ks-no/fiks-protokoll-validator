using System;
using System.IO;
using System.Linq;
using KS.FiksProtokollValidator.WebAPI.TjenerValidator.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Configuration;

namespace KS.FiksProtokollValidator.WebAPI.Data
{
    public class FiksIOMessageDBContext : DbContext
    {
        public FiksIOMessageDBContext(DbContextOptions<FiksIOMessageDBContext> options)
            : base(options)
        {
        }

        public DbSet<TestCase> TestCases { get; set; }
        public DbSet<TestSession> TestSessions { get; set; }
        public DbSet<FiksResponseTest> FiksResponseTest { get; set; }
        public DbSet<FiksRequest> FiksRequest { get; set; }
        public DbSet<FiksResponse> FiksResponse { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TestCase>().HasIndex(t => t.TestId).IsUnique();

            if (Database.IsSqlite())
            {
                MarkDateTimesAsUtcOnRead(modelBuilder);
            }
        }

        private static void MarkDateTimesAsUtcOnRead(ModelBuilder modelBuilder)
        {
            var utcConverter = new ValueConverter<DateTime, DateTime>(
                value => value,
                value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

            var dateTimeProperties = modelBuilder.Model.GetEntityTypes()
                .SelectMany(entityType => entityType.GetProperties())
                .Where(property => property.ClrType == typeof(DateTime));

            foreach (var property in dateTimeProperties)
            {
                property.SetValueConverter(utcConverter);
            }
        }

        public static DbContextOptionsBuilder UsePostgres(DbContextOptionsBuilder optionsBuilder, string connectionString)
        {
            return optionsBuilder
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention();
        }
    }
    
    public class FiksIOMessageDBContextFactory : IDesignTimeDbContextFactory<FiksIOMessageDBContext>
    {
        public FiksIOMessageDBContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<FiksIOMessageDBContext>();
            FiksIOMessageDBContext.UsePostgres(optionsBuilder, connectionString);

            return new FiksIOMessageDBContext(optionsBuilder.Options);
        }
    }
}
