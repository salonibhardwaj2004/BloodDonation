using System;
using System.Collections.Generic;
using System.Text;

using System.Threading.Tasks;
using BloodDonation.Domain.Entities;

namespace BloodDonation.Application.Interfaces
{
    public interface IDonationRepository
    {
        Task AddAsync(Donation donation);
    }
}
