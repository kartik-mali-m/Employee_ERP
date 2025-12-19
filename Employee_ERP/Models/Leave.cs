using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class Leave
    {
        [Key]
        public int LeaveId { get; set; }

        public int EmpId { get; set; }

        public string EmployeeName { get; set; }

        public string Reason { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; }
    }
}
