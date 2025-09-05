using Camagru42.Data;
using Camagru42.Models;
using Camagru42.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Camagru42.Controllers
{
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public CommentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }

        // GET: Comments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comment = await _context.Comment
                .Include(c => c.Post)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (comment == null)
            {
                return NotFound();
            }

            return View(comment);
        }

        [Authorize]
        [HttpPost]
        // GET: Comments/Create
        public IActionResult Create()
        {
            ViewData["PostId"] = new SelectList(_context.Post, "Id", "Id");
            return View();
        }

        // POST: Comments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Id,Author,Content,CreatedAt,PostId")] Comment comment)
        {

            var user = await _userManager.GetUserAsync(User);
            var owner = await _userManager.FindByNameAsync(comment.Author);
            var post = await _context.Post.FindAsync(comment.PostId);
            var postUrl = Url.Action(
                        "Details",                // action
                        "Posts",                  // controller
                        new { id = post.Id },     // route values
                        Request.Scheme            // http or https
            );

            comment.Author = user.UserName;
            comment.CreatedAt = DateTime.UtcNow;
            if (ModelState.IsValid)
            {
                if (user.ReceiveNotification)
                    await _emailSender.SendEmailAsync(owner.Email, "Comment on your post",
                        $"Hello!<br> {user.UserName} has commented your post: \"{post.Title}\". Check your post by <a href=\"{postUrl}\">clicking here</a>.");
                _context.Add(comment);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Posts", new { id = comment.PostId }); // _Comment.cshtml renders a single comment
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }
            }
            ViewData["PostId"] = new SelectList(_context.Post, "Id", "Id", comment.PostId);
            return RedirectToAction("Details", "Posts", new { id = comment.PostId });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateAjax([FromBody] Comment model)
        {
            if (string.IsNullOrWhiteSpace(model.Content))
                return BadRequest("Content is required.");

            var user = await _userManager.GetUserAsync(User);
            var post = await _context.Post.FindAsync(model.PostId);
            var owner = await _userManager.FindByIdAsync(post.AuthorId);
            var postUrl = Url.Action(
                        "Details",                // action
                        "Posts",                  // controller
                        new { id = post.Id },     // route values
                        Request.Scheme            // http or https
            );

            if (user.ReceiveNotification)
            {
                var safeContent = WebUtility.HtmlEncode(model.Content);
                await _emailSender.SendEmailAsync(owner.Email, $"{user.UserName} has commented your post \"{post.Title}\"",
                    $"Hello! <br>{user.UserName} has commented \"{safeContent}\" at {DateTime.UtcNow.ToString("HH:mm")} your post : \"{post.Title}\". Check your post by <a href=\"{postUrl}\">clicking here</a>.");
            }

            model.Author = user.UserName;
            model.CreatedAt = DateTime.UtcNow;
            _context.Add(model);
            await _context.SaveChangesAsync();

            return Json(new
            {
                author = model.Author ?? "Anonymous",
                content = model.Content,
                createdAt = model.CreatedAt.ToString("MMMM dd, yyyy, HH:mm", System.Globalization.CultureInfo.GetCultureInfo("en-US")),
                commentCount = _context.Comment.Count(c => c.PostId == model.PostId)
            });
        }

        // GET: Comments/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comment = await _context.Comment.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }
            ViewData["PostId"] = new SelectList(_context.Post, "Id", "Id", comment.PostId);
            return View(comment);
        }

        // POST: Comments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Author,Content,CreatedAt,PostId")] Comment comment)
        {
            if (id != comment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(comment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CommentExists(comment.Id))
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
            ViewData["PostId"] = new SelectList(_context.Post, "Id", "Id", comment.PostId);
            return View(comment);
        }

        // GET: Comments/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comment = await _context.Comment
                .Include(c => c.Post)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (comment == null)
            {
                return NotFound();
            }

            return View(comment);
        }

        // POST: Comments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var comment = await _context.Comment.FindAsync(id);
            if (comment != null)
            {
                _context.Comment.Remove(comment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CommentExists(int id)
        {
            return _context.Comment.Any(e => e.Id == id);
        }
    }
}
