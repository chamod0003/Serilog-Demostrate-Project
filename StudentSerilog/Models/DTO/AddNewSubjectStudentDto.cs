namespace StudentSerilog.Models.DTO
{
    public class AddNewSubjectStudentDto
    {
        public int StudentId { get; set; }
        public int SubjectId { get; set; }

        public DateTime DateTime { get; set; } = DateTime.Now;

    }
}
