using BloodDonation.Application.DTOs;
using BloodDonation.Application.Interfaces;
using BloodDonation.Domain.Entities;

namespace BloodDonation.Application.Services
{
    public class DonorService
    {
        private readonly IDonorRepository _donorRepository;

        public DonorService(IDonorRepository donorRepository)
        {
            _donorRepository = donorRepository;
        }
        public async Task RegisterDonor(RegisterDonorDto registerDonorDto)
        {
            var donor = new Donor
            {
                UserId = registerDonorDto.UserId,
                BloodGroup = registerDonorDto.BloodGroup,
                IsAvailable = registerDonorDto.IsAvailable,
                LastDonationDate = registerDonorDto.LastDonationDate
            };

            await _donorRepository.AddDonor(donor);
        }

        // Check whether a user is a registered donor (returns null if not)
        public async Task<Donor?> IsDonor(Guid userId)
        {
            return await _donorRepository.IsDonor(userId);
        }

        // Retrieve all registered donors
        public async Task<List<Donor>> GetAllDonors()
        {
            return await _donorRepository.GetAllDonors();
        }

        // Update donor availability or last donation date
        public async Task UpdateDonor(RegisterDonorDto dto)
        {
            var donor = new Donor
            {
                UserId = dto.UserId,
                BloodGroup = dto.BloodGroup,
                IsAvailable = dto.IsAvailable,
                LastDonationDate = dto.LastDonationDate
            };
            await _donorRepository.UpdateDonor(donor);
        }

        // Remove a donor profile by user ID
        public async Task RemoveDonor(Guid userId)
        {
            await _donorRepository.RemoveDonor(userId);
        }
    }
}
