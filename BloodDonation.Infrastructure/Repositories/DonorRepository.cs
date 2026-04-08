using BloodDonation.Application.Interfaces;
using BloodDonation.Domain.Entities;
using BloodDonation.Domain.Enums;
using BloodDonation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloodDonation.Infrastructure.Repositories
{
    public class DonorRepository : IDonorRepository
    {
        private readonly AppDbContext _context;
        public DonorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddDonor(Donor donor)
        {
            _context.Donors.Add(donor);
            await _context.SaveChangesAsync();
        }

        public async Task<Donor?> IsDonor(Guid userId)
        {
            return await _context.Donors.FindAsync(userId);
        }

        public async Task<List<Donor>> GetAllDonors()
        {
            return await _context.Donors.ToListAsync();
        }

        public async Task UpdateDonor(Donor donor)
        {
            _context.Donors.Update(donor);
            await _context.SaveChangesAsync();
        }
        public async Task RemoveDonor(Guid userId)
        {
            var donor = await _context.Donors.FindAsync(userId);
            if (donor != null)
            {
                _context.Donors.Remove(donor);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<Donor>> GetByBloodGroupAsync(BloodGroup bloodGroup)
        {
            return await _context.Donors
               .Include(d => d.User)
               .Where(d => d.BloodGroup == bloodGroup && d.IsAvailable)
               .ToListAsync();
        }
    }
}
