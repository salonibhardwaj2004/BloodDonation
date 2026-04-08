using BloodDonation.Application.Interfaces;
using BloodDonation.Domain.Entities;
using BloodDonation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloodDonation.Infrastructure.Repositories
{
    public class BloodRequestRepository: IBloodRequestRepository
    {
        private readonly AppDbContext _context;
        public BloodRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BloodRequest bloodRequest)
        {
            await _context.BloodRequests.AddAsync(bloodRequest);
            await _context.SaveChangesAsync();
        }
        public async Task<BloodRequest?> GetByIdAsync(Guid id)
        {
            return await _context.BloodRequests
                .FirstOrDefaultAsync(br => br.Id == id);
        }
        public async Task<List<BloodRequest>> GetAllAsync()
        {
            return await _context.BloodRequests.ToListAsync();
        }

        public async Task UpdateAsync(BloodRequest bloodRequest)
        {
            _context.BloodRequests.Update(bloodRequest);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var request = await _context.BloodRequests.FindAsync(id);

            if (request != null)
            {
                _context.BloodRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
        }
    }
}