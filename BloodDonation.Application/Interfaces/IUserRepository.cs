using BloodDonation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodDonation.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User> RegisterUser(User user);
        Task<User?> GetByPhoneAsync(string phoneNumber);
    }
}
