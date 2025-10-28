using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography.X509Certificates;

namespace MICROAPI.Models
{
    public class LoginResponse
    {
        public bool Success { get; set; }

        public string? Message { get; set; } 

        public string? SessionId    { get; set; }

        public UserInfo? User {  get; set; }


    }

    public class UserInfo
    {
        public int UserId { get; set; } 

        public string UserName { get; set; }    = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();



    }
}
