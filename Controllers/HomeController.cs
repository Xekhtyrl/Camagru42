using System.Diagnostics;
using Camagru42.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Camagru42.Data;

namespace Camagru42.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            int TotalPosts = await _context.Post.CountAsync();

            // Load posts with their comments (if you have navigation property)
            var posts = await _context.Post
                .Include(p => p.Author)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt) // newest first
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)TotalPosts / pageSize);
            ViewBag.CurrentPage = page;

            return View(posts); // Pass list to Index.cshtml
        }

        public async Task<IActionResult> LoadPage(int page = 1, int pageSize = 5)
        {
            Console.WriteLine("Loading page: " + page);
            var posts = await _context.Post
                .Include(p => p.Author)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt) // newest first
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PartialView("PageContent", posts);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
