using Camagru42.Data;
using Camagru42.Models;
using Camagru42.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;
using Image = SixLabors.ImageSharp.Image;
using Point = SixLabors.ImageSharp.Point;

namespace Camagru42.Controllers
{
    public class PostsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;


        public PostsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IFileService fileService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
        }

        // GET: Posts
        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            var TotalPosts = await _context.Post.CountAsync();

            var posts = await _context.Post
                .Include(p => p.Author)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt) // newest first
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)TotalPosts / pageSize);
            ViewBag.CurrentPage = page;

            return View(posts);
        }

        // GET: Posts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Post
                .Include(p => p.Author)   // 👈 this loads the related ApplicationUser
                .Include(p => p.Comments) // 👈 this loads related comments
                .FirstOrDefaultAsync(m => m.Id == id);
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        private void LoadPreviousPosts(ApplicationUser user)
        {
            var previousPosts = _context.Post
               .Where(p => p.AuthorId == user.Id)
               .OrderByDescending(p => p.CreatedAt)
               .Take(5) // limit to 5
               .ToList();

            ViewBag.PreviousPosts = previousPosts;
        }
        // GET: Posts/Create
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);

            // Fetch previous posts by this user
            LoadPreviousPosts(user);

            return View();
        }


        // POST: Posts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Author,Img,Likes,CreatedAt")] Post post, IFormFile? imageFile, string? capturedImagePath)
        {
            var user = await _userManager.GetUserAsync(User);

            if ((imageFile == null || imageFile.Length == 0) && string.IsNullOrEmpty(capturedImagePath))
            {
                ModelState.AddModelError("", "You must either upload an image or take a picture with the webcam.");
                LoadPreviousPosts(user);
                return View(post);
            }
            if (ModelState.IsValid && (imageFile != null || capturedImagePath != null))
            {
                post.AuthorId = user.Id;
                post.Likes = 0;

                if (imageFile != null && imageFile.Length > 0)
                {
                    using var stream = imageFile.OpenReadStream();
                    var uploadResult = await _fileService.UploadAsync(stream, imageFile.FileName);

                    post.Img = uploadResult.FilePath;
                }
                else if (!string.IsNullOrEmpty(capturedImagePath))
                    post.Img = capturedImagePath;

                user.PostIds.Add(post.Id);
                _context.Add(post);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //else
            //{
            //    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);

            //    Console.WriteLine(string.Join("\n", errors));
            //}
            return View(post);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UploadWithOverlay([FromBody] ImageOverlayModel model)
        {
            var rawData = model.ImageBase64.Split(',')[1];
            var webcamBytes = Convert.FromBase64String(rawData);

            using var webcamImage = await Image.LoadAsync(new MemoryStream(webcamBytes));

            // Load overlay from wwwroot/overlays folder
            Console.WriteLine("Model : ", model);
            var overlayPath = Path.Combine("wwwroot/overlays", model.Overlay.Name);
            using var overlayImage = await Image.LoadAsync(overlayPath);

            overlayImage.Mutate(x => x.Resize(model.Overlay.Width, model.Overlay.Height));
            webcamImage.Mutate(x => x.DrawImage(overlayImage, new Point(model.Overlay.X, model.Overlay.Y), 1f));

            var fileName = $"{Guid.NewGuid():N}.png";
            var savePath = Path.Combine("wwwroot/uploads", fileName);

            await webcamImage.SaveAsync(savePath, new PngEncoder());

            return Ok(new { filePath = $"/uploads/{fileName}" });
        }

        public class ImageOverlayModel
        {
            public string? ImageBase64 { get; set; }
            public OverlayData? Overlay { get; set; }
        }

        public class OverlayData
        {
            public string? Name { get; set; }
            public int X { get; set; }
            public int Y { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
        }


        // GET: Posts/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Post.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }

        // POST: Posts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description")] Post updatedPost)
        {
            if (id != updatedPost.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Load the existing post from DB
                    var existingPost = await _context.Post.FindAsync(id);
                    if (existingPost == null)
                    {
                        return NotFound();
                    }

                    // Only update fields that the user is allowed to edit
                    existingPost.Title = updatedPost.Title;
                    existingPost.Description = updatedPost.Description;

                    // Don’t touch Author, Likes, Img, CreatedAt, etc.
                    _context.Update(existingPost);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PostExists(updatedPost.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            return View(updatedPost);
        }


        // GET: Posts/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Post
                .FirstOrDefaultAsync(m => m.Id == id);
            var user = await _userManager.GetUserAsync(User);

            if (!user.PostIds.Contains(post.Id))
            {
                return Forbid(); // User is not the author, deny access
            }

            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        // POST: Posts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var post = await _context.Post.FindAsync(id);
            var user = await _userManager.GetUserAsync(User);

            user.PostIds.Remove(id);

            _fileService.DeleteAsync(post.Img);

            if (post != null)
            {
                _context.Post.Remove(post);
            }

            await _context.SaveChangesAsync();
            return Redirect("/Home/Index");
        }

        private bool PostExists(int id)
        {
            return _context.Post.Any(e => e.Id == id);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Like(int id)
        {
            var post = await _context.Post.FindAsync(id);
            var user = await _userManager.GetUserAsync(User);

            if (post == null) return NotFound();

            Console.WriteLine("Like called for post ID: " + id);
            if (post.LikedByIDs.Contains(user.Id))
            {
                Console.WriteLine($"User {user.Id} already liked this post, decrementing likes.");
                post.Likes--; // If user already liked, decrement likes
                post.LikedByIDs.Remove(user.Id); // Remove user from liked list
            }
            else
            {
                Console.WriteLine($"User {user.Id} has not liked this post, incrementing likes.");
                post.Likes++; // If user hasn't liked, increment likes
                post.LikedByIDs.Add(user.Id); // Add user to liked list
            }
            await _context.SaveChangesAsync();

            // If called via AJAX, return just the new like count
            return Json(new { likes = post.Likes });
        }

        public async Task<IActionResult> GetUserPosts(string userName, int page = 1, int pageSize = 5)
        {
            var TotalPosts = await _context.Post
                .Where(p => p.Author.UserName == userName)
                .CountAsync();

            if (string.IsNullOrEmpty(userName))
            {
                return BadRequest("User ID is required.");
            }
            var posts = await _context.Post
                .Where(p => p.Author.UserName == userName)
                .Include(p => p.Author)   // 👈 Load Author with each Post
                .OrderByDescending(p => p.CreatedAt) // newest first
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)TotalPosts / pageSize);
            ViewBag.CurrentPage = page;

            return View(posts); // Reuse the Index view to display user posts
        }
    }
}
