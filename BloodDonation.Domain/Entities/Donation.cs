using BloodDonation.Domain.Enums;
using BloodDonation.Domain.Common;

namespace BloodDonation.Domain.Entities;

public class Donation : BaseEntity
{
    public Guid DonorId { get; set; }
    public Donor Donor { get; set; }

    public Guid BloodRequestId { get; set; }
    public BloodRequest BloodRequest { get; set; }

    public DateTime DonationDate { get; set; }
}