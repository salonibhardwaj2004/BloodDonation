using BloodDonation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodDonation.Application.DTOs
{
    public class CreateBloodRequestDto
    {
        public Guid UserId { get; set; }

        public BloodGroup BloodGroup { get; set; }

        public int UnitsRequired { get; set; }

        public string HospitalName { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public DateTime RequiredDate { get; set; }
    }
}
