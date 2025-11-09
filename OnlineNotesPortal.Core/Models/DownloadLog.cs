namespace OnlineNotesPortal.Core.Models
{
    public class DownloadLog
    {
        public int Id { get; set; }
        public int NoteId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime DownloadedAt { get; set; } = DateTime.UtcNow;
    }
}
