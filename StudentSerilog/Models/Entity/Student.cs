using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSerilog.Models.Entity
{
    public class Student
    {
        [Key]

        public int StudentId { get; set; }

        [Required]

        public string StudentName { get; set; }

        public int? Age { get; set; }


        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }


        public ICollection<Student_Subject> Student_Subjects { get; set; }

    }
}

