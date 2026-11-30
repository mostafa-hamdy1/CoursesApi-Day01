using CoursesApi.Data;
using CoursesApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoursesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext db;

        public CourseController(AppDbContext db)
        {
            this.db = db;
        }

        // GET api/course
        [HttpGet]
        public IActionResult get()
        {
            var courses = db.Courses.ToList();
            if (courses.Count == 0)
                return NotFound();
            return Ok(courses);
        }

        // DELETE api/course/5
        [HttpDelete("{id:int}")]
        public IActionResult deleteCourse(int id)
        {
            var course = db.Courses.Find(id);
            if (course == null)
                return NotFound();

            db.Courses.Remove(course);
            db.SaveChanges();
            return Ok(db.Courses.ToList());
        }

        // PUT api/course/5
        [HttpPut("{id:int}")]
        public IActionResult put(int id, Course course)
        {
            if (id != course.Id)
                return BadRequest();

            var old = db.Courses.Find(id);
            if (old == null)
                return NotFound();

            old.Crs_name = course.Crs_name;
            old.crs_desc = course.crs_desc;
            old.Duration = course.Duration;
            db.SaveChanges();
            return NoContent();   // 204
        }

        // POST api/course
        [HttpPost]
        public IActionResult post(Course course)
        {
            if (course == null)
                return BadRequest();

            db.Courses.Add(course);
            db.SaveChanges();
            return CreatedAtAction(nameof(getById), new { id = course.Id }, course);   // 201
        }

        // GET api/course/5
        [HttpGet("{id:int}")]
        public IActionResult getById(int id)
        {
            var course = db.Courses.Find(id);
            if (course == null)
                return NotFound();
            return Ok(course);
        }

        // GET api/course/name/C#
        [HttpGet("name/{name}")]
        public IActionResult couseByName(string name)
        {
            var course = db.Courses.FirstOrDefault(c => c.Crs_name == name);
            if (course == null)
                return NotFound();
            return Ok(course);
        }
    }
}