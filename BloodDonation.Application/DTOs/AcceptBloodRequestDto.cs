using System;
using System.Collections.Generic;
using System.Text;

namespace BloodDonation.Application.DTOs
{
    public class AcceptBloodRequestDto
    {
        public Guid BloodRequestId { get; set; }
        public Guid DonorId { get; set; }
    }
}
