using System.ComponentModel.DataAnnotations;

namespace RoleBasedAuthorizationPractise.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
        public string MovieName { get; set; }
        public string Director { get; set; }

        public double? Rating { get; set; }
    }
}
