using Microsoft.EntityFrameworkCore;
using SemiconductorTest.API.Models.Entities;

namespace SemiconductorTest.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Lot> Lots { get; set; }

        public DbSet<Device> Devices { get; set; }

        public DbSet<TestParameter> TestParameters { get; set; }

        public DbSet<UploadBatch> UploadBatches { get; set; }

        public DbSet<TestResult> TestResults { get; set; }

        public DbSet<Alert> Alerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Primary Keys
            modelBuilder.Entity<Lot>()
                .HasKey(l => l.LotId);

            modelBuilder.Entity<Device>()
                .HasKey(d => d.DeviceId);

            modelBuilder.Entity<TestParameter>()
                .HasKey(p => p.ParameterId);

            modelBuilder.Entity<UploadBatch>()
                .HasKey(u => u.UploadId);

            modelBuilder.Entity<TestResult>()
                .HasKey(t => t.ResultId);

            modelBuilder.Entity<Alert>()
                .HasKey(a => a.AlertId);

            // Lot - Device (One to Many)
            modelBuilder.Entity<Device>()
                .HasOne(d => d.Lot)
                .WithMany(l => l.Devices)
                .HasForeignKey(d => d.LotId);

            // Device - TestResult (One to Many)
            modelBuilder.Entity<TestResult>()
                .HasOne(t => t.Device)
                .WithMany(d => d.TestResults)
                .HasForeignKey(t => t.DeviceId);

            // TestParameter - TestResult (One to Many)
            modelBuilder.Entity<TestResult>()
                .HasOne(t => t.TestParameter)
                .WithMany(p => p.TestResults)
                .HasForeignKey(t => t.ParameterId);

            // UploadBatch - TestResult (One to Many)
            modelBuilder.Entity<TestResult>()
                .HasOne(t => t.UploadBatch)
                .WithMany(u => u.TestResults)
                .HasForeignKey(t => t.UploadId);

            // Lot - Alert (One to Many)
            modelBuilder.Entity<Alert>()
                .HasOne(a => a.Lot)
                .WithMany(l => l.Alerts)
                .HasForeignKey(a => a.LotId);

            // TestParameter - Alert (One to Many)
            modelBuilder.Entity<Alert>()
                .HasOne(a => a.TestParameter)
                .WithMany(p => p.Alerts)
                .HasForeignKey(a => a.ParameterId);

            // UploadBatch - Alert (One to Many)
            modelBuilder.Entity<Alert>()
                .HasOne(a => a.UploadBatch)
                .WithMany(u => u.Alerts)
                .HasForeignKey(a => a.UploadId);

            // Configure decimal precision
            modelBuilder.Entity<TestParameter>()
                .Property(p => p.LSL)
                .HasPrecision(18, 6);

            modelBuilder.Entity<TestParameter>()
                .Property(p => p.USL)
                .HasPrecision(18, 6);

            modelBuilder.Entity<TestResult>()
                .Property(t => t.MeasurementValue)
                .HasPrecision(18, 6);
        }
    }
}