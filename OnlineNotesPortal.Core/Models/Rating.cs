using System.ComponentModel.DataAnnotations;

namespace OnlineNotesPortal.Core.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public int NoteId { get; set; }
        public string UserId { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Stars { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
