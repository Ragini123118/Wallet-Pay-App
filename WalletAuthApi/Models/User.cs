using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
 
namespace WalletAuthApi.Models
{
    public class User : IdentityUser
    {
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
 
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
 
        public bool IsActive { get; set; } = true;
 
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
 
        public DateTime? LastLoginDate { get; set; }
 
        // Navigation properties    }
    }
    public static class RoleNames
    {
        public const string ProjectAdmin = "ProjectAdmin";
        public const string AccountManager = "AccountManager";
    }
 
}   