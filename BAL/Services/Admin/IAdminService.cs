using BAL.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Services.Admin
{
    public interface IAdminService
    {
        Task<object> GetAllBookingDetails();
        Task<UserDetails> GetAllTrial();
        string GenerateJwt(string UserId, string Email, string Role, bool Logout);
    }
}
