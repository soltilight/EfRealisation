using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Country = EfProject.Model.Country;
using System.Configuration;

namespace EfProject.SqlServer
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Country> Countries { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = @"Data Source=(localdb)\mssqllocaldb;
                Integrated Security=SSPI;
                Initial Catalog=WorldCountries2;
                Timeout=5;
                TrustServerCertificate=True;";
            //string connectionString = ConfigurationManager.AppSettings["useStorage"] ?? "default";
            optionsBuilder.UseSqlServer(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>(entity =>
            {
                entity.ToTable("WorldCountries2");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ShortName).HasColumnName("ShortName");
                entity.Property(e => e.LongName).HasColumnName("FullName");
                entity.Property(e => e.Alpha2Code).HasColumnName("Alpha2Code");
                entity.Property(e => e.Alpha3Code).HasColumnName("Alpha3Code");
                entity.Property(e => e.NumericCode).HasColumnName("NumericCode");
                entity.Property(e => e.Population).HasColumnName("Population");
                entity.Property(e => e.Area).HasColumnName("Area");
                
            });
            
        }
    }
}



