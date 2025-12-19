using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        public int EmpId { get; set; }

        public DateTime Date { get; set; }

        public string Status { get; set; }
    }
}
