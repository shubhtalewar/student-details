using System.ComponentModel.DataAnnotations;

namespace AspNetCoreCrudDemo.Models
{
    public class Student
    {
        [Key]
        [Display(Name = "Student ID")]
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "Student Name")] // for Annotation
        public string Name { get; set; }

        public string Email { get; set; }

        public string Contact { get; set; }

        [Display(Name = "Student Course")] // for Annotation
        public string Course { get; set; }

        
    }
}
