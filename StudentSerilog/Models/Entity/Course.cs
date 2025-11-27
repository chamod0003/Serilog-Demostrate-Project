using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSerilog.Models.Entity
{
    public class Course
    {
        [Key]

        public int CourseId { get; set; }

        [Required]

        public string CourseName { get; set; }

        [Required]

        public int CourseFee { get; set; }

        public int? DiscountPercentage { get; set; }

        [NotMapped]

        public int FinalPrice
        {
            get
            {
                int discount = DiscountPercentage ?? 0;
                return CourseFee - (CourseFee * discount / 100);
            }
        }

        public ICollection<Student> Students { get; set; }

        public ICollection<Subject> Subjects { get; set; }



    }
}
