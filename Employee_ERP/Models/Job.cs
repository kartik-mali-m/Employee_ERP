namespace Employee_ERP.Models
{
    public class Job
    {
        public int JobId { get; set; }

        public string JobTitle { get; set; }

        public string JobDescription { get; set; }

        public string JobType { get; set; }   // Full-Time / Intern

        public string Location { get; set; }

        public string ExperienceRequired { get; set; }

      
    }
}
