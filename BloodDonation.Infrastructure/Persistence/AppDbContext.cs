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
            .WithOne(u => u.Donor)
            .HasForeignKey<Donor>(d => d.UserId);

        modelBuilder.Entity<BloodRequest>()
            .HasOne(br => br.User)
            .WithMany(u => u.BloodRequests)
            .HasForeignKey(br => br.UserId)
            .OnDelete(DeleteBehavior.NoAction);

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