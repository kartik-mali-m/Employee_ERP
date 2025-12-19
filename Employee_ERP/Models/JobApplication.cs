using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class JobApplication
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public int JobId { get; set; }

        [Required]
        public int UserId { get; set; }

        public string Message { get; set; }

        public DateTime AppliedOn { get; set; } = DateTime.Now;
    }
}
