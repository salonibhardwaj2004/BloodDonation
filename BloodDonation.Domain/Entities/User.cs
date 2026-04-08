using BloodDonation.Domain.Common;
using BloodDonation.Domain.Enums;

namespace BloodDonation.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string PasswordHash { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public Donor? Donor { get; set; }
    public ICollection<BloodRequest> BloodRequests { get; set; }

}