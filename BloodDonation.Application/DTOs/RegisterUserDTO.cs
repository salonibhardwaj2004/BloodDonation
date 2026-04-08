using System;
using System.Collections.Generic;
using System.Text;

namespace BloodDonation.Application.DTOs
{
    public class RegisterUserDto
    {
        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Password { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}
