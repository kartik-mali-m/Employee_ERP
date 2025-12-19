using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class Interview
    {
        [Key]
        public int InterviewId { get; set; }

        public string CandidateName { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
    }
}
