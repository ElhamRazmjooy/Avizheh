namespace NotificationSystem.Domain.Domain
{
    public class NotificationAttemptDomain
    {
        public Guid Id { get; private set; }
        public Guid NotificationId { get; private set; }
        public DateTime AttemptDate { get; private set; }
        public bool IsSuccessful { get; private set; }
        public string? ErrorMessage { get; private set; }
        public NotificationAttemptDomain(Guid notificationId, bool isSuccessful, string? errorMessage = null)
        {
            Validate(notificationId);

            Id = Guid.NewGuid();
            NotificationId = notificationId;
            AttemptDate = DateTime.UtcNow;
            IsSuccessful = isSuccessful;
            ErrorMessage = errorMessage;
        }

        private static void Validate(Guid notificationId)
        {
            if (notificationId == Guid.Empty)
                throw new ArgumentException("NotificationId cannot be empty.", nameof(notificationId));
        }

        private NotificationAttemptDomain()
        {
        }
        public static NotificationAttemptDomain Reconstitute(Guid id, Guid notificationId, DateTime attemptDate,
            bool isSuccessful, string? errorMessage) 
            {
                Validate(notificationId);

                if (id == Guid.Empty)
                    throw new ArgumentException("Id is required.", nameof(id));

                if (attemptDate == default)
                    throw new ArgumentException("AttemptDate is required.", nameof(attemptDate));

                return new NotificationAttemptDomain
                {
                     Id = id,
                     NotificationId = notificationId,
                     AttemptDate = attemptDate,
                     IsSuccessful = isSuccessful,
                     ErrorMessage = errorMessage
                };
        }
    }
}
