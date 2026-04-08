using BloodDonation.Domain.Entities;
using BloodDonation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodDonation.Application.DTOs
{
    public class RegisterDonorDto
    {
        public Guid UserId { get; set; }

        public BloodGroup BloodGroup { get; set; }

        public bool IsAvailable { get; set; }

        public DateTime? LastDonationDate { get; set; }
    }
}
