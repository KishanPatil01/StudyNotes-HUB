//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using OnlineNotesPortal.Core.Enums;
//using OnlineNotesPortal.Data;

//namespace OnlineNotesPortal.Web.Controllers
//{
//    [Authorize(Roles = "Admin")]
//    public class AdminController : Controller
//    {
//        private readonly ApplicationDbContext _context;
//        public AdminController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // Show pending notes
//        public IActionResult Index()
//        {
//            var pendingNotes = _context.Notes
//                .Where(n => n.Status == NoteStatus.Pending)
//                .ToList();

//            return View(pendingNotes);
//        }

//        // Approve a note
//        public IActionResult Approve(int id)
//        {
//            var note = _context.Notes.Find(id);
//            if (note == null) return NotFound();

//            note.Status = NoteStatus.Approved;
//            _context.SaveChanges();
//            return RedirectToAction(nameof(Index));
//        }

//        // Reject a note
//        public IActionResult Reject(int id)
//        {
//            var note = _context.Notes.Find(id);
//            if (note == null) return NotFound();

//            note.Status = NoteStatus.Rejected;
//            _context.SaveChanges();
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineNotesPortal.Core.Enums;
using OnlineNotesPortal.Data;

namespace OnlineNotesPortal.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Show all notes (approved, pending, rejected)
        public IActionResult Index()
        {
            var allNotes = _context.Notes
                .Include(n => n.UploadedByUser)
                .OrderByDescending(n => n.UploadedAt)
                .ToList();

            return View(allNotes);
        }

        // ✅ Approve note
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var note = _context.Notes.Find(id);
            if (note != null)
            {
                note.Status = NoteStatus.Approved;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ✅ Reject note
        [HttpPost]
        public IActionResult Reject(int id)
        {
            var note = _context.Notes.Find(id);
            if (note != null)
            {
                note.Status = NoteStatus.Rejected;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ✅ Delete note permanently
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var note = _context.Notes.Find(id);
            if (note != null)
            {
                _context.Notes.Remove(note);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}

