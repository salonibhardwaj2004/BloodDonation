using BloodDonation.Domain.Entities;
using BloodDonation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodDonation.Application.Interfaces
{
    public interface IDonorRepository
    {
            Task AddDonor(Donor donor);

            Task<Donor?> IsDonor(Guid userId);

            Task<List<Donor>> GetAllDonors();

            Task UpdateDonor(Donor donor);

            Task RemoveDonor(Guid userId);
            Task<List<Donor>> GetByBloodGroupAsync(BloodGroup bloodGroup);
    }
    
}
