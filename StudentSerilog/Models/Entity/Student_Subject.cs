using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSerilog.Models.Entity
{
    public class Student_Subject
    {
        [Key]

        public int Id { get; set; }

        [ForeignKey("StudentId")]
        public int StudentId { get; set; }
        public Student Student { get; set; }


        [ForeignKey("SubjectId")]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }


        public DateTime DateTime { get; set; }=DateTime.Now;
    }
}
