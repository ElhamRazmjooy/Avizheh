using NotificationSystem.Domain.Entities;
using NotificationSystem.Domain.Specifications;

namespace NotificationSystem.Domain.Repositories
{
    public interface INotificationRepository
    {
        Task AddAsync(NotificationEntity NotificationEntity);
        Task<NotificationEntity?> GetByIdAsync(Guid id);
        Task UpdateAsync(NotificationEntity NotificationEntity);
        Task<IEnumerable<NotificationEntity>> GetAllAsync();
        Task<IEnumerable<NotificationEntity>> GetAllAsync(ISpecification<NotificationEntity> specification);
    }
}
