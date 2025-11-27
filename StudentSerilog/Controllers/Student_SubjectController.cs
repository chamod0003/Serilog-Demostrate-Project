using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentSerilog.Data;
using StudentSerilog.Models.DTO;

namespace StudentSerilog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Student_SubjectController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        public Student_SubjectController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> Onpost([FromBody] AddNewSubjectStudentDto dto)
        {
            // Validate SubjectId exists
            var subjectExists = await dbContext.Subjects.AnyAsync(s => s.SubjectId == dto.SubjectId);
            if (!subjectExists)
            {
                return BadRequest("Invalid SubjectId. Subject does not exist.");
            }
            var studentExists = await dbContext.Students.AnyAsync(s => s.StudentId == dto.StudentId);
            if (!studentExists)
            {
                return BadRequest("Invalid StudentId. Student does not exist.");
            }
            var student_Subject = new Models.Entity.Student_Subject()
            {
                StudentId = dto.StudentId,
                SubjectId = dto.SubjectId,
                DateTime = dto.DateTime,
            };
            await dbContext.Student_Subjects.AddAsync(student_Subject);
            await dbContext.SaveChangesAsync();
            return Ok(student_Subject);
        }

        [HttpGet]
        public async Task<IActionResult> OnGetAllStudent_Subjects()
        {
            var student_subjects = from ss in dbContext.Student_Subjects
                                   join s in dbContext.Students on ss.StudentId equals s.StudentId
                                   join sub in dbContext.Subjects on ss.SubjectId equals sub.SubjectId
                                   select new
                                   {
                                       ss.Id,
                                       StudentName = s.StudentName,
                                       SubjectName = sub.SubjectName,
                                       ss.DateTime
                                   };
            return Ok(await student_subjects.ToListAsync());
        }


    }
}
