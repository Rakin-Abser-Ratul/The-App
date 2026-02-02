using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace The_App.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Requirement: User's name for the management table
        [Required]
        public string FullName { get; set; } = string.Empty;

        // Requirement: Status (Unverified/Active/Blocked)
        [Required]
        public string Status { get; set; } = "Unverified";

        // Requirement: Used for sorting the table
        public DateTime? LastLoginTime { get; set; }
    }
}
