using Laboratorio14.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio14.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {

        private readonly SchoolContext _context;

        public StudentController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet("search")]
        public IActionResult Search(
        [FromQuery] string name = "",
        [FromQuery] string lastname = "",
        [FromQuery] string email = "")
        {
            var query = _context.Students
                .Where(s => s.Active);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.FirstName.Contains(name));

            if (!string.IsNullOrWhiteSpace(lastname))
                query = query.Where(s => s.LastName.Contains(lastname));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(s => s.Email.Contains(email));

            var students = query
                .OrderByDescending(s => s.LastName)
                .Select(s => new
                {
                    s.StudentId,
                    s.FirstName,
                    s.LastName,
                    s.Email,
                    s.Active
                })
                .ToList();

            return Ok(students);
        }

        [HttpGet("search-by-grade")]
        public IActionResult SearchByNameAndGrade(
        [FromQuery] string name = "",
        [FromQuery] string grade = "")
        {
            var query = _context.Students
                .Where(s => s.Active)
                .Include(s => s.Grade)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.FirstName.Contains(name));

            if (!string.IsNullOrWhiteSpace(grade))
                query = query.Where(s => s.Grade.Name.Contains(grade));

            var list = query
                .OrderByDescending(s => s.Grade.Name)
                .Select(s => new
                {
                    // Datos del estudiante
                    s.StudentId,
                    s.FirstName,
                    s.LastName,
                    s.Email,
                    s.Active,

                    // Datos del grado
                    Grade = new
                    {
                        s.Grade.GradeId,
                        s.Grade.Name,
                        s.Grade.Description,
                        s.Grade.Active
                    }
                })
                .ToList();

            return Ok(list);
        }

        [HttpGet("enrolled-by-course")]
        public IActionResult GetEnrolledByCourse([FromQuery] string course = "")
        {
            var query = _context.Enrollments
                .Where(e => e.Active)
                .Include(e => e.Student)
                .Include(e => e.Course)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(course))
                query = query.Where(e => e.Course.Name.Contains(course));

            var list = query
                .OrderBy(e => e.Course.Name)
                .ThenBy(e => e.Student.LastName)
                .Select(e => new
                {
                    // Datos del estudiante
                    Student = new
                    {
                        e.Student.StudentId,
                        e.Student.FirstName,
                        e.Student.LastName,
                        e.Student.Active
                    },

                    // Datos del curso
                    Course = new
                    {
                        e.Course.CourseId,
                        e.Course.Name,
                        e.Course.Credit,
                        e.Course.Active
                    },

                    // Datos de la matrícula
                    Enrollment = new
                    {
                        e.EnrollmentId,
                        e.Date,
                        e.Active
                    }
                })
                .ToList();

            return Ok(list);
        }

        [HttpGet("enrolled-by-grade")]
        public IActionResult GetEnrolledByGrade([FromQuery] string grade = "")
        {
            var query = _context.Enrollments
                .Where(e => e.Active)
                .Include(e => e.Student)
                    .ThenInclude(s => s.Grade)
                .Include(e => e.Course)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(grade))
                query = query.Where(e => e.Student.Grade.Name.Contains(grade));

            var list = query
                .OrderBy(e => e.Course.Name)
                .ThenBy(e => e.Student.LastName)
                .Select(e => new
                {
                    Student = new
                    {
                        e.Student.StudentId,
                        e.Student.FirstName,
                        e.Student.LastName,
                        Grade = new
                        {
                            e.Student.Grade.GradeId,
                            e.Student.Grade.Name
                        }
                    },
                    Course = new
                    {
                        e.Course.CourseId,
                        e.Course.Name,
                        e.Course.Credit
                    },
                    Enrollment = new
                    {
                        e.EnrollmentId,
                        e.Date,
                        e.Active
                    }
                })
                .ToList();

            return Ok(list);
        }




    }
}
