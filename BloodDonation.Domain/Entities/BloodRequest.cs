using BloodDonation.Domain.Enums;
using BloodDonation.Domain.Common;

namespace BloodDonation.Domain.Entities;

public class BloodRequest : BaseEntity
{
    public Guid UserId { get; set; }

    public BloodGroup BloodGroup { get; set; }

    public int UnitsRequired { get; set; }

    public string HospitalName { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public DateTime RequiredDate { get; set; }

    public Status Status { get; set; }

    public User User { get; set; }
}