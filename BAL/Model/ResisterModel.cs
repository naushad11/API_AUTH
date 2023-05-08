using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BAL.Model
{
    public class ResisterModel
    {
        [Required (ErrorMessage ="User name required")]
        public string name { get; set; }
        [Required(ErrorMessage = "email required")]
        public string email { get; set; }
        [Required(ErrorMessage = "password required")]
        public string password { get; set; }
        [Required(ErrorMessage = "Confirm Password required")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Role required")]
        public string Role { get; set; }
        public string user_ids { get; set; }
    }
    public class UserLoginRequest
    {
        [Required(ErrorMessage = "UserName Is Mandatory")]
        public string name { get; set; }

        [Required(ErrorMessage = "Password Is Mandatory")]
        public string password { get; set; }
    }
    public class UserLoginResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public UserLoginInformation data { get; set; }
        public string Token { get; set; }
    }
    public class UserLoginInformation
    {
        public string user_id { get; set; }
        public string name { get; set; }
        public string role { get; set; }
    }
    public class GetInformationResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public List<GetInformation> getInformation { get; set; }
        public string Token { get; set; }
    }

    public class GetInformation
    {
        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string salary { get; set; }
        public string gender { get; set; }
        public bool is_active { get; set; }
    }
    public class UserLogOutResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
    }
    public class UserDetails
    {
        public int id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public int salary { get; set; }
        public string gender { get; set; }
        public int is_active { get; set; }
    }
}
