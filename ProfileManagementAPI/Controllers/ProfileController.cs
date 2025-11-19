using Microsoft.AspNetCore.Mvc;
using ProfileManagementAPI.Data;
using ProfileManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ProfileManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/profile
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Age,
                    u.Email,
                    u.Username,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        // POST: api/profile/add
        [HttpPost("add")]
        public async Task<ActionResult<object>> AddUser([FromBody] User user)
        {
            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                return BadRequest(new { error = "Email already exists" });

            if (await _context.Users.AnyAsync(u => u.Username == user.Username))
                return BadRequest(new { error = "Username already exists" });

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User added successfully",
                user = new { user.UserId, user.Name, user.Age, user.Email, user.Username }
            });
        }

        // PUT: api/profile/edit/{id}
        [HttpPut("edit/{id}")]
        public async Task<IActionResult> EditUser(int id, [FromBody] UserUpdateRequest request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { error = "User not found" });

            // Check if email is being used by another user
            if (await _context.Users.AnyAsync(u => u.Email == request.Email && u.UserId != id))
                return BadRequest(new { error = "Email already exists" });

            user.Name = request.Name;
            user.Age = request.Age;
            user.Email = request.Email;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User updated successfully",
                user = new { user.UserId, user.Name, user.Age, user.Email, user.Username }
            });
        }

        // DELETE: api/profile/delete/{id}
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { error = "User not found" });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully" });
        }

        // POST: api/profile/changepassword
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
                return NotFound(new { error = "User not found" });

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password changed successfully" });
        }
    }

    public class UserUpdateRequest
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
    }

    public class ChangePasswordRequest
    {
        public int UserId { get; set; }
        public string NewPassword { get; set; } = string.Empty;
    }
}