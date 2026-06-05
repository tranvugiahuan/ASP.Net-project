using Microsoft.AspNetCore.Identity; 
namespace FinalProject.AppData
{
    public class AppUser : IdentityUser
    {
        public String? FullName { get; set; }
        public String? Address { get; set; }
        
    }
}
