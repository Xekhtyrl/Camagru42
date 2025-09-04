namespace Camagru42.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string? Author { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int PostId { get; set; } // Foreign key to the Post
        public Post? Post { get; set; } // Navigation property to the Post

        public Comment()
        {

        }
    }
}
