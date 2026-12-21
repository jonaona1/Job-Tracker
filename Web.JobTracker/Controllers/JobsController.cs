using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Web.JobTracker.Data;
using Web.JobTracker.Models;
using Microsoft.AspNetCore.Authorization;

namespace Web.JobTracker.Controllers
{
    [Authorize]
    public class JobsController : Controller
    {
        private readonly AppDbContext _db;

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public JobsController(AppDbContext db)
        {
            _db= db;
        }

        
        public async Task<IActionResult> Index(string? status)
        {
            var jobs = _db.JobApplications.Where(j => j.UserId == CurrentUserId);

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<AppStatus>(status, out var parsed))
                jobs = jobs.Where(j => j.Status == parsed);

            ViewBag.CurrentStatus = status;
            return View(await jobs.OrderByDescending(j => j.DateApplied).ToListAsync());
        }

        
        public IActionResult Create() => View(new JobApplication());

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(JobApplication job)
        {
            if (!ModelState.IsValid) return View(job);
            job.Id = 0;
            job.UserId = CurrentUserId;
            _db.JobApplications.Add(job);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Edit(int id)
        {
            var job = await _db.JobApplications.FirstOrDefaultAsync(j => j.Id == id && j.UserId == CurrentUserId);
            if (job == null) return NotFound();
            return View(job);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, JobApplication job)
        {
            if (id != job.Id) return BadRequest();
            if (!ModelState.IsValid) return View(job);
            if (!await _db.JobApplications.AnyAsync(j => j.Id == id && j.UserId == CurrentUserId)) return NotFound();
            job.UserId = CurrentUserId;
            _db.JobApplications.Update(job);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var job = await _db.JobApplications.FirstOrDefaultAsync(j => j.Id == id && j.UserId == CurrentUserId);
            if (job != null)
            {
                _db.JobApplications.Remove(job);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
