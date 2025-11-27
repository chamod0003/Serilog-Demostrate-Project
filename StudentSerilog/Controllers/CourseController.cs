using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentSerilog.Data;
using StudentSerilog.Models.DTO;
using StudentSerilog.Models.Entity;

namespace StudentSerilog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public CourseController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]

        public async Task<IActionResult> OnPost([FromBody] AddNewCourseDto dto)
        {
            var AddNewCourse = new Course()
            {
                CourseName = dto.CourseName,
                CourseFee = dto.CourseFee,
                DiscountPercentage = dto.DiscountPercentage,
            };
            dbContext.Courses.Add(AddNewCourse);
            await dbContext.SaveChangesAsync();
            return Ok(AddNewCourse);
        }

        [HttpGet]

        public async Task<IActionResult> GetCourse()
        {
            var Course = await dbContext.Courses.ToListAsync();
            return Ok(Course);
        }

        [HttpGet]
        [Route("{CourseId:int}")]

        public async Task<IActionResult> GetProductsById([FromRoute] int CourseId)
        {
            var course = await dbContext.Courses.FindAsync(CourseId);
            if (course == null)
            {
                return NotFound("Course Not Found");
            }
            return Ok(course);

        }

        [HttpPut]
        [Route("{CourseId:int}")]

        public async Task<IActionResult> UpdateCourseById(int CourseId, [FromBody] UpdateCourseDto dto)
        {
            var course = await dbContext.Courses.FindAsync(CourseId);
            if (course == null)
            {
                return NotFound("Course Not Found");
            }
            course.CourseName = dto.CourseName;
            course.CourseFee = dto.CourseFee;
            course.DiscountPercentage = dto.DiscountPercentage;
            await dbContext.SaveChangesAsync();
            return Ok(course);
        }

        [HttpDelete]
        [Route("{CourseId:int}")]

        public async Task<IActionResult> DeleteCourseByID(int CourseId)
        {
            var DeleteCourse = await dbContext.Courses.FindAsync(CourseId);
            if (DeleteCourse == null)
            {
                return NotFound("course Not Found");
            }
            dbContext.Courses.Remove(DeleteCourse);
            await dbContext.SaveChangesAsync();
            return Ok("Course Deleted Successfully");
        }

        
    }
}
