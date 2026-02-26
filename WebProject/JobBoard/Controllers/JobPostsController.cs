using JobBoard.Data;
using JobBoard.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Controllers
{
    // İş ilanları CRUD işlemlerini yöneten controller
    public class JobPostsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobPostsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /JobPosts
        // Tüm ilanların listesi (Herkes görebilir)
        public async Task<IActionResult> Index()
        {
            // İlanları kategorileriyle birlikte getir
            var jobPosts = await _context.JobPosts
                .Include(j => j.Category)
                .OrderByDescending(j => j.CreatedDate)
                .ToListAsync();
            return View(jobPosts);
        }

        // GET: /JobPosts/Details/5
        // İlan detayl sayfası
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobPost = await _context.JobPosts
                .Include(j => j.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jobPost == null)
            {
                return NotFound();
            }

            return View(jobPost);
        }

        // GET: /JobPosts/Create
        // Yeni ilan ekleme formu (Sadece giriş yapmış kullanıcılar)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            // ViewBag ile kategorileri dropdown için gönderiyoruz
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: /JobPosts/Create
        // Yeni ilan kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,CompanyName,CategoryId")] JobPost jobPost)
        {
            if (ModelState.IsValid)
            {
                jobPost.CreatedDate = DateTime.Now;
                _context.Add(jobPost);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Hata durumunda kategorileri tekrar yükle
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", jobPost.CategoryId);
            return View(jobPost);
        }

        // GET: /JobPosts/Edit/5
        // İlan düzenleme formu
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobPost = await _context.JobPosts.FindAsync(id);
            if (jobPost == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", jobPost.CategoryId);
            return View(jobPost);
        }

        // POST: /JobPosts/Edit/5
        // İlan güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,CompanyName,CreatedDate,CategoryId")] JobPost jobPost)
        {
            if (id != jobPost.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jobPost);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobPostExists(jobPost.Id))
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

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", jobPost.CategoryId);
            return View(jobPost);
        }

        // GET: /JobPosts/Delete/5
        // İlan silme onay sayfası
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobPost = await _context.JobPosts
                .Include(j => j.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jobPost == null)
            {
                return NotFound();
            }

            return View(jobPost);
        }

        // POST: /JobPosts/Delete/5
        // İlan silme işlemi
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jobPost = await _context.JobPosts.FindAsync(id);
            if (jobPost != null)
            {
                _context.JobPosts.Remove(jobPost);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JobPostExists(int id)
        {
            return _context.JobPosts.Any(e => e.Id == id);
        }
    }
}
