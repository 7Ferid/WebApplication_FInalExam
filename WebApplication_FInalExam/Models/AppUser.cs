using Microsoft.AspNetCore.Identity;

namespace WebApplication_FInalExam.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
