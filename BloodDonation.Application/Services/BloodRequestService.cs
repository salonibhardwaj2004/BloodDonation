using BloodDonation.Application.DTOs;
using BloodDonation.Application.Interfaces;
using BloodDonation.Domain.Entities;
using BloodDonation.Domain.Enums;
using System;

namespace BloodDonation.Application.Services
{
    public class BloodRequestService
    {
        private readonly IBloodRequestRepository _bloodRequestRepository;
        private readonly IDonorRepository _donorRepository;
        private readonly IDonationRepository _donationRepository;

        public BloodRequestService(
            IBloodRequestRepository bloodRequestRepository, 
            IDonorRepository donorRepository,
            IDonationRepository donationRepository)
        {
            _bloodRequestRepository = bloodRequestRepository;
            _donorRepository = donorRepository;
            _donationRepository = donationRepository;
        }
        public async Task<List<Donor>> CreateBloodRequestAsync(CreateBloodRequestDto dto)
        {
            var bloodRequest = new BloodRequest
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                BloodGroup = dto.BloodGroup,
                UnitsRequired = dto.UnitsRequired,
                HospitalName = dto.HospitalName,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                RequiredDate = dto.RequiredDate,
                Status = Status.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _bloodRequestRepository.AddAsync(bloodRequest);

            // Fetch matched donors instantly
            return await _donorRepository.GetByBloodGroupAsync(dto.BloodGroup);
        }

        // Get All Requests
        public async Task<List<BloodRequest>> GetAllRequestsAsync()
        {
            return await _bloodRequestRepository.GetAllAsync();
        }

        // Get Request By Id
        public async Task<BloodRequest?> GetRequestByIdAsync(Guid id)
        {
            return await _bloodRequestRepository.GetByIdAsync(id);
        }

        // Delete Request
        public async Task DeleteRequestAsync(Guid id)
        {
            await _bloodRequestRepository.DeleteAsync(id);
        }

        // Match Donors
        public async Task<List<Donor>> MatchDonors(Guid requestId)
        {
            var request = await _bloodRequestRepository.GetByIdAsync(requestId);
            if (request == null) return new List<Donor>();

            return await _donorRepository.GetByBloodGroupAsync(request.BloodGroup);
        }

        // Accept Blood Request
        public async Task<bool> AcceptBloodRequestAsync(AcceptBloodRequestDto dto)
        {
            var request = await _bloodRequestRepository.GetByIdAsync(dto.BloodRequestId);
            if (request == null || request.Status != Status.Pending)
                return false;

            var donor = await _donorRepository.IsDonor(dto.DonorId);
            if (donor == null)
                return false;

            // Update Request Status
            request.Status = Status.Accepted;
            await _bloodRequestRepository.UpdateAsync(request);

            return true;
        }
        // Complete Blood Request
        public async Task<bool> CompleteBloodRequestAsync(CompleteBloodRequestDto dto)
        { 
            var request = await _bloodRequestRepository.GetByIdAsync(dto.BloodRequestId);
            if (request == null || request.Status != Status.Accepted)
                return false;

            var donor = await _donorRepository.IsDonor(dto.DonorId);
            if (donor == null)
                return false;

            request.Status = Status.Completed;
            await _bloodRequestRepository.UpdateAsync(request);

            // Update Donor Latest Donation Date
            donor.LastDonationDate = DateTime.UtcNow;
            await _donorRepository.UpdateDonor(donor);

            // Log Donation
            var donation = new Donation
            {
                Id = Guid.NewGuid(),
                DonorId = dto.DonorId,
                BloodRequestId = dto.BloodRequestId,
                DonationDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };
            await _donationRepository.AddAsync(donation);

            return true;
        }
    }
}