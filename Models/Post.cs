using System.ComponentModel.DataAnnotations;

namespace Camagru42.Models
{
    public class Post
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public string? AuthorId { get; set; }
        public ApplicationUser? Author { get; set; }
        public string? Img { get; set; }
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public int Likes { get; set; }
        public List<string> LikedByIDs { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Post()
        {
                
        }
    }
}
