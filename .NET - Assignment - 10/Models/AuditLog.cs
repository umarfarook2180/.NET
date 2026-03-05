namespace ProjectTrackerPro.Models
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}