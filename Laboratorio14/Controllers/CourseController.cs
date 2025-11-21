using Laboratorio14.Models;
using Laboratorio14.Request;
using Laboratorio14.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Laboratorio14.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly SchoolContext _context;

        public CourseController(SchoolContext context)
        {
            _context = context;
        }

        // GET: api/course
        [HttpGet]
        public IActionResult GetAll()
        {
            var courses = _context.Courses
                .Where(c => c.Active)
                .Select(c => new CourseResponse
                {
                    CourseId = c.CourseId,
                    Name = c.Name,
                    Credit = c.Credit,
                    Active = c.Active
                })
                .ToList();

            return Ok(courses);
        }

        // GET: api/course/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var course = _context.Courses
                .Where(c => c.CourseId == id && c.Active)
                .Select(c => new CourseResponse
                {
                    CourseId = c.CourseId,
                    Name = c.Name,
                    Credit = c.Credit,
                    Active = c.Active
                })
                .FirstOrDefault();

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        // POST: api/course
        [HttpPost]
        public IActionResult Create([FromBody] CourseRequest request)
        {
            var course = new Course
            {
                Name = request.Name,
                Credit = request.Credit,
                Active = true
            };

            _context.Courses.Add(course);
            _context.SaveChanges();

            return Ok(new CourseResponse
            {
                CourseId = course.CourseId,
                Name = course.Name,
                Credit = course.Credit,
                Active = course.Active
            });
        }

        // PUT: api/course/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CourseRequest request)
        {
            var course = _context.Courses.FirstOrDefault(c => c.CourseId == id && c.Active);
            if (course == null)
                return NotFound();

            course.Name = request.Name;
            course.Credit = request.Credit;

            _context.SaveChanges();

            return Ok(new CourseResponse
            {
                CourseId = course.CourseId,
                Name = course.Name,
                Credit = course.Credit,
                Active = course.Active
            });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.CourseId == id && c.Active);
            if (course == null)
                return NotFound();

            course.Active = false;
            _context.SaveChanges();

            return Ok(new { message = "Course deleted logically." });
        }
    }

}
