using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSerilog.Models.Entity
{
    public class Lecturer
    {
        [Key]
        public int LecturerId { get; set; }
        [Required]
        public string LecturerName { get; set; }
        public string? Department { get; set; }

        [ForeignKey("SubjectId")]
        public Subject Subjects { get; set; }
    }
}
