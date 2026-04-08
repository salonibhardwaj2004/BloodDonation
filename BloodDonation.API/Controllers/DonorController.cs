using BloodDonation.Application.DTOs;
using BloodDonation.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonorController: ControllerBase
    {
        private readonly DonorService _donorService;

        public DonorController(DonorService donorService)
        {
            _donorService = donorService;
        }
        [HttpPost("register")]
        public async Task<IActionResult>RegisterDonor([FromBody] RegisterDonorDto dto)
        {
            await _donorService.RegisterDonor(dto);
            return Ok("Donor registered successfully.");
        }

        [HttpGet("is-donor/{userId}")]
        public async Task<IActionResult> IsDonor(Guid userId)
        {
            var donor = await _donorService.IsDonor(userId);
            if (donor == null)
            {
                return NotFound("User is not a registered donor.");
            }
            return Ok(donor);
        }

        [HttpGet("GetAllDonor")]
        public async Task<IActionResult> GetAllDonors()
        {
            var donors = await _donorService.GetAllDonors();
            return Ok(donors);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateDonor([FromBody] RegisterDonorDto dto)
        {
            await _donorService.UpdateDonor(dto);
            return Ok("Donor updated successfully.");
        }

        [HttpDelete("remove/{userId}")]
        public async Task<IActionResult> RemoveDonor(Guid userId)
        {
            await _donorService.RemoveDonor(userId);
            return Ok("Donor removed successfully.");
        }
    }
}
