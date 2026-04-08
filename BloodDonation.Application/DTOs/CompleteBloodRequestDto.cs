using System;

namespace BloodDonation.Application.DTOs
{
    public class CompleteBloodRequestDto
    {
        public Guid BloodRequestId { get; set; }
        public Guid DonorId { get; set; }
    }
}
