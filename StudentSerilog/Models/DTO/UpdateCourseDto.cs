namespace StudentSerilog.Models.DTO
{
    public class UpdateCourseDto
    {
        public string CourseName { get; set; }

        public int CourseFee { get; set; }

        public int? DiscountPercentage { get; set; }
    }
}
