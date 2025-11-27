using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSerilog.Models.Entity
{
    public class Subject
    {
        [Key]

        public int SubjectId { get; set; }

        [Required]

        public string SubjectName { get; set; }

        public string? Content { get; set; }


        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        public ICollection<Student_Subject> Student_Subjects { get; set; }

        public ICollection<Lecturer> Lecturers { get; set; }    

    }
}
