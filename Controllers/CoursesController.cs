using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using week1.Data.DB;
using week1.Entities;

namespace week1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController(AppDBContext dbContext) : ControllerBase
    {
        // private AppDBContext dbContext;
        // public CoursesController(AppDBContext dbContext)
        // {

        // }
        [HttpPost]
        public IActionResult AddCourse(Course course)
        {
            dbContext.Courses.Add(course);
            dbContext.SaveChanges();
            return Ok("Sucessfully Created");
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var allCourses = await dbContext.Courses.ToListAsync();
            return Ok("Successfully displayed");
        }
        [HttpGet("modules")]
        public async Task<IActionResult> GetAllCoursesWithModules()
        {
            var allCourses = await dbContext.Courses.Select(
                c => new { c.Id, c.Name, c.DurationYears, ModuleCount = c.Modules.Count,c.Modules}
            )
            .ToListAsync();
            return Ok(allCourses);
        }
    }
}