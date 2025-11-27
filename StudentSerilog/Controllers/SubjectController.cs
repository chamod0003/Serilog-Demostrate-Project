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
    public class SubjectController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public SubjectController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]

        public async Task<IActionResult> OnPostNewSubject([FromBody] AddNewSubjectDto dto)
        {
            var Subject = new Subject()
            {
                SubjectName = dto.SubjectName,
                Content = dto.Content,
                CourseId = dto.CourseId,
            };
            await dbContext.Subjects.AddAsync(Subject);
            await dbContext.SaveChangesAsync();
            return Ok();

        }

        [HttpGet]

        public async Task<IActionResult> onGetAllSubjects()
        {
            var subjects = await (from S in dbContext.Subjects
                                  join C in dbContext.Courses on S.CourseId equals C.CourseId
                                  select new
                                  {
                                      S.SubjectId,
                                      S.SubjectName,
                                      S.Content,
                                      CourseName = C.CourseName
                                  }).ToListAsync();
            return Ok(subjects);
        }

        [HttpGet]
        [Route("{SubjectId:int}")]

        public async Task<IActionResult> GetByStudentById([FromRoute]int SubjectId)
        {
            var subject = await (from S in dbContext.Subjects
                                 join C in dbContext.Courses on S.CourseId equals C.CourseId
                                 where S.SubjectId == SubjectId
                                 select new
                                 {
                                     S.SubjectId,
                                     S.SubjectName,
                                     S.Content,
                                     CourseName = C.CourseName
                                 }).FirstOrDefaultAsync();

            if (subject == null)
            {
                return NotFound();
            }

            return Ok(subject);
        }

        [HttpGet]
        [Route("Course/{CourseId:int}")]

        public async Task<IActionResult> GetAllSubjectByCourseId(int CourseId)
        {
            var Subjects = await (from S in dbContext.Subjects
                                  join C in dbContext.Courses on S.CourseId equals C.CourseId
                                  where S.CourseId== CourseId
                                  select new
                                  {
                                      S.SubjectId,
                                      S.SubjectName,
                                      S.Content,
                                      CourseName = C.CourseName
                                  }
                ).ToListAsync();

            if (Subjects == null)
            {
                return NotFound();
            }

            return Ok(Subjects);
        }

        [HttpPut]
        [Route("{SubjectId:int}")]

        public async Task<IActionResult> UpdateSubjectById(int SubjectId, [FromBody] UpdateSubjectDto dto)
        {
            var Subject = await dbContext.Subjects.FindAsync(SubjectId);
            if (Subject == null)
            {
                return NotFound();
            }

            Subject.SubjectName = dto.SubjectName;
            Subject.Content = dto.Content;


            await dbContext.SaveChangesAsync();
            return Ok(Subject);
        }

        [HttpDelete]
        [Route("{SubjectId:int}")]

        public async Task<IActionResult> DeleteSubjectById(int SubjectId)
        {
            var DeleteSubject = await dbContext.Subjects.FindAsync(SubjectId);
            if (DeleteSubject == null)
            {
                return NotFound();
            }

            dbContext.Subjects.Remove(DeleteSubject);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
