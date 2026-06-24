using System.ComponentModel.DataAnnotations;

namespace SmartLeaveFlow.Models
{
    public class LeaveRequest
    {
        [Key]
        public int LeaveId { get; set; }

        public int EmployeeId { get; set; }

        public string LeaveType { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; } = "Pending";
    }
}