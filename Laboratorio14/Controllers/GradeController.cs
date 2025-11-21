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
    public class GradeController : ControllerBase
    {
        private readonly SchoolContext _context;

        public GradeController(SchoolContext context)
        {
            _context = context;
        }

        // GET: api/grade
        [HttpGet]
        public IActionResult GetAll()
        {
            var grades = _context.Grades
                .Where(g => g.Active)
                .Select(g => new GradeResponse
                {
                    GradeId = g.GradeId,
                    Name = g.Name,
                    Description = g.Description,
                    Active = g.Active
                })
                .ToList();

            return Ok(grades);
        }

        // GET: api/grade/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var grade = _context.Grades
                .Where(g => g.GradeId == id && g.Active)
                .Select(g => new GradeResponse
                {
                    GradeId = g.GradeId,
                    Name = g.Name,
                    Description = g.Description,
                    Active = g.Active
                })
                .FirstOrDefault();

            if (grade == null)
                return NotFound();

            return Ok(grade);
        }

        // POST: api/grade
        [HttpPost]
        public IActionResult Create([FromBody] GradeRequest request)
        {
            var grade = new Grade
            {
                Name = request.Name,
                Description = request.Description,
                Active = true
            };

            _context.Grades.Add(grade);
            _context.SaveChanges();

            return Ok(new GradeResponse
            {
                GradeId = grade.GradeId,
                Name = grade.Name,
                Description = grade.Description,
                Active = grade.Active
            });
        }

        // PUT: api/grade/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] GradeRequest request)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.GradeId == id && g.Active);
            if (grade == null)
                return NotFound();

            grade.Name = request.Name;
            grade.Description = request.Description;

            _context.SaveChanges();

            return Ok(new GradeResponse
            {
                GradeId = grade.GradeId,
                Name = grade.Name,
                Description = grade.Description,
                Active = grade.Active
            });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.GradeId == id && g.Active);
            if (grade == null)
                return NotFound();

            grade.Active = false;
            _context.SaveChanges();

            return Ok(new { message = "Grade deleted logically." });
        }
    }

}
