using BloodDonation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodDonation.Application.Interfaces
{
    public interface IBloodRequestRepository
    {
        Task AddAsync(BloodRequest request);

        Task<BloodRequest> GetByIdAsync(Guid id);

        Task<List<BloodRequest>> GetAllAsync();

        Task UpdateAsync(BloodRequest request);

        Task DeleteAsync(Guid id);
    }
}
