using System.ComponentModel.DataAnnotations;

namespace EVote.Web.Models
{
    public class ProfileViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Employee ID")]
        public string? EmployeeId { get; set; }

        public string? Department { get; set; }

        [Display(Name = "Profile Image URL")]
        public string? ProfileImageUrl { get; set; }
    }
}
