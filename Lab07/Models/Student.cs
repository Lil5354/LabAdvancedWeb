using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab07.Models
{
    public class Student
    {
        public int ID { get; set; }
        
        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
        [Column("FirstName")]
        [Display(Name = "First Name")]
        public string FirstMidName { get; set; } = string.Empty;
        
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Enrollment Date")]
        public DateTime EnrollmentDate { get; set; }
        
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string? Email { get; set; }
        
        [Phone]
        [Display(Name = "Phone Number")]
        [StringLength(20)]
        public string? Phone { get; set; }
        
        [StringLength(200)]
        [Display(Name = "Address")]
        public string? Address { get; set; }
        
        [StringLength(255)]
        [Display(Name = "Photo")]
        public string? PhotoPath { get; set; }
        
        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return LastName + ", " + FirstMidName;
            }
        }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}


