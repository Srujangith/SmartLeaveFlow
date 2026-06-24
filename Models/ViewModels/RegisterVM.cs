using System.ComponentModel.DataAnnotations;

namespace SmartLeaveFlow.Models.ViewModels
{
    public class RegisterVM
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Role { get; set; } = "Employee";
    }
}