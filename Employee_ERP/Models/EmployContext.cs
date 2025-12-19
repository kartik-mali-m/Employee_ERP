using Employee_ERP.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class EmployContext:DbContext
    {

        public EmployContext(DbContextOptions<EmployContext> options) : base(options)
        {
        }

        public DbSet<User> Users{  get; set; }
        public DbSet<Employee> Employees{ get; set; }
        public DbSet<HR> HRs { get; set; } 
        public DbSet<Attendance> Attendances{ get; set; }
        public DbSet<Leave> Leends{ get; set; }
        
        public IEnumerable<object> Leaves { get; internal set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }
        public DbSet<ExamQuestion> ExamQuestions { get; set; }
        public DbSet<ExamAttempt> ExamAttempts { get; set; }


    }
}
