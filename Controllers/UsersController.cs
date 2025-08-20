using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoleBasedAuthorizationPractise.Models;
using System.Threading.Tasks;

namespace RoleBasedAuthorizationPractise.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly MovieContext _context;

        public UsersController(MovieContext context)
        {
            _context = context;
        }

        //  Get all users (Admin only)
        [HttpGet]
     
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        // Get user by Id (Admin only)
        [HttpGet("{id}")]
      
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        //  Register a new user (Open for all)
        [HttpPost("register")]
        
        public async Task<IActionResult> Register([FromBody] User user)
        {
            if (await _context.Users.AnyAsync(u => u.UserName == user.UserName))
            {
                return BadRequest("Username already exists");
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "User registered successfully" });
        }

        //  Update user (Admin only)
        [HttpPut("{id}")]
      
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User updatedUser)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            user.UserName = updatedUser.UserName;
            user.Password = updatedUser.Password;
            user.Role = updatedUser.Role;
            user.Email = updatedUser.Email;

            await _context.SaveChangesAsync();
            return Ok(new { Message = "User updated successfully" });
        }

        //  Delete user (Admin only)
        [HttpDelete("{id}")]
    
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "User deleted successfully" });
        }
    }
}
