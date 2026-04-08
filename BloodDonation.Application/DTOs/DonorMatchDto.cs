using BloodDonation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodDonation.Application.DTOs
{
    public class DonorMatchDto
    {
        public Guid DonorId { get; set; }
        public string Name { get; set; }
        public BloodGroup BloodGroup { get; set; }
        public DateTime? LastDonationDate { get; set; }
        public double? Distance { get; set; }
    }
}
