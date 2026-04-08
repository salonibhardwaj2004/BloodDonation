using BloodDonation.Application.DTOs;
using BloodDonation.Application.Interfaces;
using BloodDonation.Domain.Entities;

namespace BloodDonation.Application.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> RegisterUser(RegisterUserDto registerUserDto)
        {
            var existingUser = await _userRepository.GetByPhoneAsync(registerUserDto.PhoneNumber);
            if (existingUser != null)
            {
                throw new InvalidOperationException("User with this phone number already exists.");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = registerUserDto.Name,
                PhoneNumber = registerUserDto.PhoneNumber,
                PasswordHash = registerUserDto.Password,
                Latitude = registerUserDto.Latitude,
                Longitude = registerUserDto.Longitude,
                CreatedAt = DateTime.UtcNow
            };

            return await _userRepository.RegisterUser(user);
        }

        public async Task<User?> LoginAsync(LoginUserDto dto)
        {
            var user = await _userRepository.GetByPhoneAsync(dto.PhoneNumber);
            if (user == null || user.PasswordHash != dto.Password)
                return null;

            return user;
        }
    }
}