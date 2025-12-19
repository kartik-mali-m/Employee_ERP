using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class ExamResult
    {
        [Key]
        public int ExamResultId { get; set; }

        public int UserId { get; set; }
        public int JobId { get; set; }

        public int Score { get; set; }
        public bool IsPassed { get; set; }

        public DateTime ExamDate { get; set; } = DateTime.Now;
    }
}
