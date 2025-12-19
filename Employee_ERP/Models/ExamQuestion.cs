using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class ExamQuestion
    {

        [Key]
        public int Id { get; set; }

        public string QuestionText { get; set; }

        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }

        public string CorrectOption { get; set; } // A/B/C/D
        public string JobRole { get; set; }
    }
}
