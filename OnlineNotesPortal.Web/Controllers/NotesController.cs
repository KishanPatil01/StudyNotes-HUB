using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineNotesPortal.Core.Enums;
using OnlineNotesPortal.Core.Models;
using OnlineNotesPortal.Data;


namespace OnlineNotesPortal.Web.Controllers
{
    public class NotesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index(string category)
        {
            var notes = _context.Notes.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                notes = notes.Where(n => n.Subject.Contains(category) || n.Tags.Contains(category));
                ViewBag.SelectedCategory = category;
            }

            return View(notes.ToList());
        }

        [Authorize]
        public IActionResult MyNotes()
        {
            var userId = _userManager.GetUserId(User);
            var myNotes = _context.Notes
                .Where(n => n.UploadedByUserId == userId)
                .ToList();

            return View(myNotes);
        }


        public IActionResult Details(int id)
        {
            var note = _context.Notes.FirstOrDefault(n => n.Id == id);
            if (note == null)
                return NotFound();

            return View(note);
        }
        [HttpGet]
        [Authorize]
        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Upload(IFormFile file, string title, string description, string subject, string tags)
        {
            if (file == null || file.Length == 0)
            {
                ViewBag.Message = "Please select a file.";
                return View();
            }

            // Save to wwwroot/uploads/notes
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "notes");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            var userId = _userManager.GetUserId(User);

            var note = new Note
            {
                Title = title,
                Description = description,
                Subject = subject,
                Tags = tags,
                FilePath = "/uploads/notes/" + fileName,
                Status = NoteStatus.Pending,   // admin approval later
                UploadedAt = DateTime.UtcNow,
                UploadedByUserId = userId,
            };

            _context.Notes.Add(note);
            _context.SaveChanges();

            ViewBag.Message = "Note uploaded successfully!";
            return View();
        }
        //public IActionResult DetailsPartial(int id)
        //{
        //    var note = _context.Notes.Include(n => n.UploadedByUser)
        //        .FirstOrDefault(n => n.Id == id);

        //    if (note == null)
        //        return Content("<div class='text-danger'>Note not found.</div>");

        //    return PartialView("_NoteDetailsPartial", note);
        //}

    }
}
