using IntroWebAPI.EF;
using IntroWebAPI.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntroWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Courses.ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound("Course not found");
            return Ok(course);
        }

      
        [HttpPost]
        public async Task<IActionResult> Create(Courses course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }

        
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> Update(int id, Courses request)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound("Course not found");

            if (!string.IsNullOrEmpty(request.Title)) course.Title = request.Title;
            if (!string.IsNullOrEmpty(request.Description)) course.Description = request.Description;
            if (!string.IsNullOrEmpty(request.Credit)) course.Credit = request.Credit;

            await _context.SaveChangesAsync();
            return Ok(course);
        }

        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound("Course not found");

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return Ok("Course deleted");
        }
    }
}