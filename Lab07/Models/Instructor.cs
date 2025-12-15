using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab07.Models
{
    public class Instructor
    {
        public int ID { get; set; }
        
        [Required]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [Column("FirstName")]
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string FirstMidName { get; set; } = string.Empty;
        
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; }
        
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string? Email { get; set; }
        
        [Phone]
        [Display(Name = "Phone Number")]
        [StringLength(20)]
        public string? Phone { get; set; }
        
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

        public ICollection<CourseAssignment> CourseAssignments { get; set; } = new List<CourseAssignment>();
        
        public OfficeAssignment? OfficeAssignment { get; set; }
    }
}


