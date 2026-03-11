using Microsoft.EntityFrameworkCore;
using BloodDonation.Domain.Entities;

namespace BloodDonation.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Donor> Donors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<BloodRequest> BloodRequests { get; set; }
    public DbSet<Donation> Donations { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // One-to-one User ? Donor
        modelBuilder.Entity<Donor>()
            .HasKey(d => d.UserId);

        modelBuilder.Entity<Donor>()
            .HasOne(d => d.User)
            .WithOne()
            .HasForeignKey<Donor>(d => d.UserId);

        // One-to-one User ? Patient
        modelBuilder.Entity<Patient>()
            .HasKey(p => p.UserId);

        modelBuilder.Entity<Patient>()
            .HasOne(p => p.User)
            .WithOne()
            .HasForeignKey<Patient>(p => p.UserId);

        modelBuilder.Entity<Donation>()
            .HasOne(d => d.Donor)
            .WithMany()
            .HasForeignKey(d => d.DonorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Donation>()
            .HasOne(d => d.BloodRequest)
            .WithMany()
            .HasForeignKey(d => d.BloodRequestId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}