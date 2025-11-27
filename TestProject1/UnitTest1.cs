using Microsoft.EntityFrameworkCore;
using StudentSerilog.Controllers;
using StudentSerilog.Data;
using StudentSerilog.Models.Entity;
using Xunit;
using Microsoft.AspNetCore.Mvc;

namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public async Task OnGetAllStudents_ReturnsOkResult_WithListOfStudents()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            using var context = new AppDbContext(options);

            // Seed data
            context.Courses.Add(new Course { CourseId = 1, CourseName = "Math" });
            context.Students.Add(new Student { StudentName = "Test Student", Age = 20, CourseId = 15 });
            context.SaveChanges();

            var controller = new StudentController(context);

            // Act
            var result = await controller.OnGetAllStudents();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}