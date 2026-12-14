using IntroWebAPI.EF;
using IntroWebAPI.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntroWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.User.ToListAsync());
        }

        // GET: api/User/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.User.FindAsync(id);
            if (user == null) return NotFound("User not found");
            return Ok(user);
        }

        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            if (await _context.User.AnyAsync(u => u.Username == user.Username))
                return BadRequest("Username already taken");

            _context.User.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> Update(int id, UserUpdateRequest request)
        {
            var user = await _context.User.FindAsync(id);
            if (user == null) return NotFound("User not found");

            if (!string.IsNullOrEmpty(request.Username)) user.Username = request.Username;
            if (!string.IsNullOrEmpty(request.Email)) user.Email = request.Email;
            if (!string.IsNullOrEmpty(request.Password)) user.Password = request.Password;

            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.User.FindAsync(id);
            if (user == null) return NotFound("User not found");

            _context.User.Remove(user);
            await _context.SaveChangesAsync();
            return Ok("User deleted");
        }

        
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _context.User.FirstOrDefaultAsync(
                u => u.Username == request.Username && u.Password == request.Password);

            if (user == null) return Unauthorized("Invalid username or password");

            return Ok(new { message = "Login successful", userId = user.Id, username = user.Username });
        }
    }

  
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UserUpdateRequest
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}