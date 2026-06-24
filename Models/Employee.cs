using System.ComponentModel.DataAnnotations;

namespace SmartLeaveFlow.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Role { get; set; } = "Employee";

        public int LeaveBalance { get; set; } = 12;
    }
}