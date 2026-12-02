namespace NotificationSystem.Domain.Entities
{
    public class NotificationAttemptEntity
    {
        public Guid Id { get; set; }
        public Guid NotificationId { get; set; }
        public DateTime AttemptDate { get; set; }
        public bool IsSuccessful { get; set; }
        public string? ErrorMessage { get; set; } 
    }
}