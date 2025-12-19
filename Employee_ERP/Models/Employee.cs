using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_ERP.Models
{
    public class Employee
    {
        [Key]
        public string EmpId { get; set; }   // Example: EM1234

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(50)]
        public string Education { get; set; }

        [StringLength(200)]
        public string Skills { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [StringLength(50)]
        public string Role { get; set; }

        public bool IsOnNoticePeriod { get; set; }

        public string Password { get; set; }

 

    }
}
