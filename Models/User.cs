using System.ComponentModel.DataAnnotations;

namespace RoleBasedAuthorizationPractise.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // e.g., "Admin", "User", etc.
        public string Email { get; set; }
        
    }
}
