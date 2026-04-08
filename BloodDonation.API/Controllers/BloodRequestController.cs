using BloodDonation.Application.DTOs;
using BloodDonation.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BloodRequestController : ControllerBase
    {
        private readonly BloodRequestService _bloodRequestService;

        public BloodRequestController(BloodRequestService bloodRequestService)
        {
            _bloodRequestService = bloodRequestService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateBloodRequest([FromBody] CreateBloodRequestDto dto)
        {
            try
            {
                var matchedDonors = await _bloodRequestService.CreateBloodRequestAsync(dto);
                return Ok(new 
                {
                    Message = "Blood request created successfully.",
                    MatchedDonors = matchedDonors.Select(d => new {
                        d.UserId,
                        UserName = d.User?.Name,
                        d.BloodGroup,
                        d.IsAvailable,
                        d.LastDonationDate
                    })
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Failed to create blood request.", error = ex.Message });
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllRequests()
        {
            var requests = await _bloodRequestService.GetAllRequestsAsync();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRequestById(Guid id)
        {
            var request = await _bloodRequestService.GetRequestByIdAsync(id);
            if (request == null)
            {
                return NotFound("Blood request not found.");
            }
            return Ok(request);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteRequest(Guid id)
        {
            await _bloodRequestService.DeleteRequestAsync(id);
            return Ok("Blood request deleted successfully.");
        }

        [HttpGet("match/{requestId}")]
        public async Task<IActionResult>Match(Guid requestId)
        {
            var result = await _bloodRequestService.MatchDonors(requestId);
            var projectedResult = result.Select(d => new {
                d.UserId,
                UserName = d.User?.Name,
                d.BloodGroup,
                d.IsAvailable,
                d.LastDonationDate
            });
            return Ok(projectedResult);
        }

        [HttpPost("accept")]
        public async Task<IActionResult> AcceptBloodRequest([FromBody] AcceptBloodRequestDto dto)
        {
            var success = await _bloodRequestService.AcceptBloodRequestAsync(dto);
            if (!success)
            {
                return BadRequest("Failed to accept blood request. It may no longer be pending or the donor is invalid.");
            }
            return Ok("Blood request accepted successfully.");
        }
        [HttpPost("complete")]
        public async Task<IActionResult> CompleteBloodRequest([FromBody] CompleteBloodRequestDto dto)
        {
            var success = await _bloodRequestService.CompleteBloodRequestAsync(dto);
            if (!success)
            {
                return BadRequest("Failed to complete blood request. Make sure it is in 'Accepted' state.");
            }
            return Ok("Blood request completed successfully.");
        }
    }
}
