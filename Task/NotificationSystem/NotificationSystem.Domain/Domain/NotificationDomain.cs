using NotificationSystem.Domain.Enums;
using System.Text.RegularExpressions;

namespace NotificationSystem.Domain.Domain
{
    public class NotificationDomain
    {
        private readonly List<NotificationAttemptDomain> attempts = new();

        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Message { get; private set; }
        public string Receiver { get; private set; }
        public NotificationType Type { get; private set; }
        public NotificationStatus Status { get; private set; }
        public int RetryCount { get; private set; }
        public NotificationDomain(string title, string message, string receiver, NotificationType type)
        {
            Validate(title, message, receiver, type);

            Id = Guid.NewGuid();
            Title = title;
            Message = message;
            Receiver = receiver;
            Type = type;
            Status = NotificationStatus.Pending;
            RetryCount = 0;
        }
        private static void Validate(string title, string message, string receiver, NotificationType type)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.", nameof(title));

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message Is Required!", nameof(message));

            if (string.IsNullOrWhiteSpace(receiver))
                throw new ArgumentException("Reciver Is Required!", nameof(receiver));

            if (!Enum.IsDefined(typeof(NotificationType), type))
                throw new ArgumentException(nameof(type),"Invalid Notification type");

            ValidateReceiver(receiver, type);
        }
        private static void ValidateReceiver(string receiver, NotificationType type)
        {
            switch (type)
            {
                case NotificationType.Sms:
                    if (!PhoneRegex.IsMatch(receiver))
                        throw new ArgumentException("Invalid PhoneNumber", nameof(receiver));
                    break;
                case NotificationType.Email:
                    if (EmailRegex.IsMatch(receiver))
                        throw new ArgumentException("Invalid Email Address", nameof(receiver));
                    break;
            }
        }
        private static readonly Regex EmailRegex = new(@"\A[^@\s]+@[^@\s]+\.[^@\s]+\z",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static readonly Regex PhoneRegex = new(@"\A09\d{9}\z", 
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
        public void AddAttempt(bool isSuccessful,int maxRetryCount, string? errorMessage = null)
        {
            if (Status != NotificationStatus.Pending)
                throw new InvalidOperationException(
                    "Only Pending notifications can have attempts recorded.");

            if (maxRetryCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxRetryCount));

            if (RetryCount >= maxRetryCount)
                throw new InvalidOperationException(
                    "Maximum retry count exceeded.");

            var attempt = new NotificationAttemptDomain(Id, isSuccessful, errorMessage);
            attempts.Add(attempt);
            RetryCount++;

            if (isSuccessful)
                MarkAsSent();
            else if (RetryCount >= maxRetryCount)
                MarkAsFailed();
        }
        private void MarkAsSent() => Status = NotificationStatus.Sent;
        private void MarkAsFailed() => Status = NotificationStatus.Failed;
        private NotificationDomain() { }
        public static NotificationDomain Reconstitute(Guid id, string title, string message, string receiver,
            NotificationType type, NotificationStatus status, int retryCount, List<NotificationAttemptDomain> _attempts)
        {
            ArgumentNullException.ThrowIfNull(_attempts);
            var notification = new NotificationDomain
            {
                Id = id,
                Title = title,
                Message = message,
                Receiver = receiver,
                Type = type,
                Status = status,
                RetryCount = retryCount
            };
            notification.attempts.AddRange(_attempts);
            return notification;
        }
    }
}
