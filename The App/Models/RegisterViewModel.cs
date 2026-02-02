using System.ComponentModel.DataAnnotations;

namespace The_App.Models
{
    public class RegisterViewModel
    {

        [Required(ErrorMessage = "Full Name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        // We don't add length requirements here because you wanted 1-character support
        public string Password { get; set; } = string.Empty;
    }
}
