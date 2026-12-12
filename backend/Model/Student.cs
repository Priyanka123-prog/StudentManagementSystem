using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Model
{
    public class Student
    {   
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string StudentName { get; set; } = string.Empty;
        [Required]
        public string StudentEmail { get; set; } = string.Empty;
        [Required]
        public string StudentMobileNo { get; set; } = string.Empty;
        [Required]
        public DateOnly StudentDOB { get; set; }
        [Required]
        public string StudentAddress { get; set; }=string.Empty;


    }
}
