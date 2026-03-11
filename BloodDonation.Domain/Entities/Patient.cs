using BloodDonation.Domain.Enums;

namespace BloodDonation.Domain.Entities;

public class Patient
{
	public Guid UserId { get; set; }
	public User User { get; set; }

	public string HospitalName { get; set; }
}