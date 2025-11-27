using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentSerilog.Controllers;
using StudentSerilog.Data;
using StudentSerilog.Models.DTO;
using StudentSerilog.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public class UnitTest2
    {
        [Fact]
        public async Task Onpost_should_add_new_subjectstudent_and_return_okresult()
        {

            //arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                  .UseInMemoryDatabase(databaseName: "TestDb")
                  .Options;
            using var context = new AppDbContext(options);
            var controller = new CourseController(context);

            var dto  = new AddNewCourseDto
            {
                CourseName = "Mathematics",
                CourseFee = 100,
                DiscountPercentage = 10
            };

            //act
            var result = await controller.OnPost(dto) as OkObjectResult;

            //assert

            Assert.NotNull(result);
            var createdCourse = result.Value as StudentSerilog.Models.Entity.Course;
            Assert.Equal("Mathematics", createdCourse.CourseName);
            Assert.Equal(1, await context.Courses.CountAsync());



        }

    }
}
