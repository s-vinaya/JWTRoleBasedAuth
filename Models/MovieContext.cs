using Microsoft.EntityFrameworkCore;

namespace RoleBasedAuthorizationPractise.Models
{
    public class MovieContext: DbContext
    {
        public DbSet<Movie> Movies { get; set; }
        public DbSet<User> Users { get; set; }
        public MovieContext(DbContextOptions<MovieContext> options): base(options)
        {

        }
    }
}
