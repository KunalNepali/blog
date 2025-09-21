using Microsoft.AspNetCore.Mvc;
using BlogWebsite.Data;
using BlogWebsite.Models;
using System.Linq;

namespace BlogWebsite.Controllers
{
    public class BlogPostsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BlogPostsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BlogPosts
        public IActionResult Index()
        {
            var posts = _context.BlogPosts
                                .OrderByDescending(p => p.CreatedAt)
                                .ToList();
            return View(posts);
        }

        // GET: BlogPosts/Details/5
        public IActionResult Details(int id)
        {
            var post = _context.BlogPosts.Find(id);
            if (post == null) return NotFound();
            return View(post);
        }

        // GET: BlogPosts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BlogPosts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BlogPost post)
        {
            if (ModelState.IsValid)
            {
                post.CreatedAt = System.DateTime.Now;
                _context.BlogPosts.Add(post);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(post);
        }

        // GET: BlogPosts/Edit/5
        public IActionResult Edit(int id)
        {
            var post = _context.BlogPosts.Find(id);
            if (post == null) return NotFound();
            return View(post);
        }

        // POST: BlogPosts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BlogPost post)
        {
            if (ModelState.IsValid)
            {
                _context.BlogPosts.Update(post);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(post);
        }

        // GET: BlogPosts/Delete/5
        public IActionResult Delete(int id)
        {
            var post = _context.BlogPosts.Find(id);
            if (post == null) return NotFound();
            return View(post);
        }

        // POST: BlogPosts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var post = _context.BlogPosts.Find(id);
            if (post != null)
            {
                _context.BlogPosts.Remove(post);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
