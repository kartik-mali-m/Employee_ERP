using System;
using System.ComponentModel.DataAnnotations;

namespace Employee_ERP.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        // ========= REGISTRATION FIELDS =========
        [Required]
        [StringLength(80)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } = "User";

        // ========= PROFILE (MANDATORY AFTER LOGIN) =========
        public string Mobile { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }

        // ========= EDUCATION =========
        public string Qualification { get; set; }
        public string Specialization { get; set; }
        public string PassingYear { get; set; }
        public string Percentage { get; set; }

        // ========= SKILLS =========
        public string Skills { get; set; }
        public string Experience { get; set; }
        public string PreferredRole { get; set; }

        // ========= CONTROL =========
        public bool IsProfileCompleted { get; set; } = false;
    }
}
