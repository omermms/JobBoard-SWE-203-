using JobBoard.Data;
using JobBoard.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity; // Eklendi
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobApplication = JobBoard.Models.JobApplication;
using System.Security.Claims; // User ID'yi almak için gerekli

namespace JobBoard.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        // Kullanıcı işlemlerini kontrol etmek için UserManager ekliyoruz
        private readonly UserManager<IdentityUser> _userManager; 

        public ApplicationsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Applications
        [Authorize]
        public async Task<IActionResult> Index()
        {
            // Şu anki kullanıcının ID'sini al
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Veritabanı sorgusunu hazırlıyoruz
            var query = _context.Applications.Include(a => a.JobPost).AsQueryable();

            // Eğer kullanıcı "Admin" DEĞİLSE, sadece kendi başvurularını görsün
            if (!User.IsInRole("Admin"))
            {
                query = query.Where(a => a.UserId == currentUserId);
            }

            var applications = await query
                .OrderByDescending(a => a.Id)
                .ToListAsync();

            return View(applications);
        }

        // GET: /Applications/Create/5
        public async Task<IActionResult> Create(int? jobPostId)
        {
            if (jobPostId == null) return NotFound();

            var jobPost = await _context.JobPosts.FindAsync(jobPostId);
            if (jobPost == null) return NotFound();

            ViewData["JobPostTitle"] = jobPost.Title;
            ViewData["JobPostId"] = jobPost.Id;

            return View();
        }

        // POST: /Applications/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize] eklemelisin ki UserId'yi alabilelim
        [Authorize] 
        public async Task<IActionResult> Create([Bind("Id,ApplicantName,ApplicantEmail,JobPostId")] JobApplication application)
        {
            application.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ModelState.Remove("UserId"); // UserId model doğrulamasından çıkarılır
            if (ModelState.IsValid)
            {
                // Başvuruyu kaydederken o anki kullanıcının ID'sini de ekliyoruz
                application.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                _context.Add(application);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Başvurunuz başarıyla alındı!";
                return RedirectToAction("Details", "JobPosts", new { id = application.JobPostId });
            }

            var jobPost = await _context.JobPosts.FindAsync(application.JobPostId);
            ViewData["JobPostTitle"] = jobPost?.Title ?? "Bilinmeyen İlan";
            ViewData["JobPostId"] = application.JobPostId;

            return View(application);
        }

        // GET: /Applications/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var application = await _context.Applications
                .Include(a => a.JobPost)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (application == null) return NotFound();

            // GÜVENLİK KONTROLÜ:
            // Şu anki kullanıcı Admin değilse VE başvuru kendisine ait değilse hata ver
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (!User.IsInRole("Admin") && application.UserId != currentUserId)
            {
                return Forbid(); // Yetkisiz erişim hatası döndürür (403)
            }

            return View(application);
        }

        // POST: /Applications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var application = await _context.Applications.FindAsync(id);
            
            if (application != null)
            {
                // GÜVENLİK KONTROLÜ (Burası çok önemli, post işleminde de kontrol edilmeli):
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!User.IsInRole("Admin") && application.UserId != currentUserId)
                {
                    return Forbid(); 
                }

                _context.Applications.Remove(application);
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}