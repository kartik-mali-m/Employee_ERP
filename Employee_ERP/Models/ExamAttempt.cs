using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class ExamAttempt
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        public int JobId { get; set; }

        public int AttemptNo { get; set; }
        public int Score { get; set; }

        public bool IsPassed { get; set; }
        public DateTime AttemptDate { get; set; }
    }
}
