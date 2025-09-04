using Microsoft.AspNetCore.Identity;

namespace Camagru42.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Bio { get; set; }
        public string? ProfilePic { get; set; }
        public bool ReceiveNotification { get; set; } = true;
        public List<int> PostIds { get; set; } = new List<int>();
        public ICollection<Post> Posts { get; set; } = new List<Post>();

    }
}
