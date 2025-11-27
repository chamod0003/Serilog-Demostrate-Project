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
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public StudentController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]

        public async Task<IActionResult> OnPostStudent([FromBody] AddNewStudentDto dto)
        {
            var AddNewStudent = new Student()
            {
                StudentName = dto.StudentName,
                Age = dto.Age,
                CourseId = dto.CourseId,
            };
            dbContext.Students.Add(AddNewStudent);
            await dbContext.SaveChangesAsync();
            return Ok(AddNewStudent);

        }



        [HttpGet]

        public async Task<IActionResult> OnGetAllStudents()
        {
            var AllStudents = await(from s in dbContext.Students
                                    join c in dbContext.Courses on s.CourseId equals c.CourseId
                                    select new 
                                    {
                                        s.StudentId,
                                        s.StudentName,
                                        s.Age,
                                        CourseName = c.CourseName
                                    }).ToListAsync();
            return Ok(AllStudents);

        }

        [HttpGet]
        [Route("{StudentId:int}")]

        public async Task<IActionResult> GetStudentById([FromRoute] int StudentId)
        {
            var Students = await dbContext.Students.FindAsync(StudentId);
            {
                if (Students == null)
                {
                    return NotFound("Not Found");
                }
            }
            return Ok(Students);

        }

        [HttpGet]
        [Route("Course/{CourseId:int}")]

        public async Task<IActionResult> GetAllStudentsByCourse([FromRoute] int CourseId)
        {
            var Sudents = await(from s in dbContext.Students
                                join c in dbContext.Courses on s.CourseId equals c.CourseId
                                where s.CourseId == CourseId
                                select new 
                                {
                                    s.StudentId,
                                    s.StudentName,
                                    s.Age,
                                    CourseName = c.CourseName
                                }).ToListAsync();
            return Ok(Sudents);



        }

        [HttpPut]
        [Route("{StudentId:int}")]

        public async Task<IActionResult> UpdateStudentDetailsById(int StudentId,[FromBody] UpdateStudentDto dto)
        {
            var student = await dbContext.Students.FindAsync(StudentId);
            {
                if (student == null)
                { 
                    return NotFound("Student Not Found");
                }
                student.StudentName = dto.StudentName;
                student.Age = dto.Age;
                student.CourseId = dto.CourseId;

                await dbContext.SaveChangesAsync();
                return Ok(student);
            }
        }

        [HttpDelete]
        [Route("{StudentId:int}")]

        public async Task<IActionResult> DeleteStudentById(int StudentId)
        {
            var DeleteStudent = await dbContext.Students.FindAsync(StudentId);
            {
                if (DeleteStudent == null)
                {
                    return NotFound("Student Not Found");
                }
                dbContext.Students.Remove(DeleteStudent);
                await dbContext.SaveChangesAsync();
                return Ok("Student Deleted Successfully");
            }
        }
    }
}
