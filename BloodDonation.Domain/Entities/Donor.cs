using BloodDonation.Domain.Enums;

namespace BloodDonation.Domain.Entities;

public class Donor
{
    public Guid UserId { get; set; }
    public User User { get; set; }

    public BloodGroup BloodGroup { get; set; }
    public DateTime? LastDonationDate { get; set; }
    public bool IsAvailable { get; set; }
    public Gender Gender { get; set; }
}