namespace NotificationSystem.Application.Notifications.Dtos
{
    public class NotificationAttemptDto
    {
        public Guid Id { get; set; }
        public Guid NotificationId { get; set; }
        public DateTime AttemptDate { get; set; }
        public bool IsSuccessful { get; set; }
        public string ErrorMessage { get; set; }
    }
}
