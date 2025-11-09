using OnlineNotesPortal.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlineNotesPortal.Core.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Subject { get; set; }

        [MaxLength(200)]
        public string? Tags { get; set; }

        [Required]
        public string FilePath { get; set; } = string.Empty;

        public string? UploadedByUserId { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public NoteStatus Status { get; set; } = NoteStatus.Pending;

        public int DownloadsCount { get; set; } = 0;
        public double AverageRating { get; set; } = 0;
        public ApplicationUser? UploadedByUser { get; set; }
    }
}
