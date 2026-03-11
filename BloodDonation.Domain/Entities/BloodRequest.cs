using BloodDonation.Domain.Enums;
using BloodDonation.Domain.Common;

namespace BloodDonation.Domain.Entities;

public class BloodRequest : BaseEntity
{
	public Guid PatientId { get; set; }
	public Patient Patient { get; set; }

	public BloodGroup BloodGroup { get; set; }
	public int UnitsRequired { get; set; }
	public UrgencyLevel UrgencyLevel { get; set; }

	public double Latitude { get; set; }
	public double Longitude { get; set; }

	public bool IsCompleted { get; set; }
}