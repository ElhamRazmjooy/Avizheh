using Mapster;
using Microsoft.EntityFrameworkCore;
using NotificationSystem.Domain.Entities;
using NotificationSystem.Domain.Repositories;
using NotificationSystem.Domain.Specifications;

namespace NotificationSystem.Infrastructure.Persistence
{
    public class NotificationRepository(NotificationDbContext context) : INotificationRepository
    {
        public async Task AddAsync(NotificationEntity entity)
        {
            await context.Notifications.AddAsync(entity);
            await context.SaveChangesAsync();
        }
        public async Task<IEnumerable<NotificationEntity>> GetAllAsync() => await context.Notifications.Include(x => x.Attempts).ToListAsync();
        public async Task<IEnumerable<NotificationEntity>> GetAllAsync(ISpecification<NotificationEntity> specification)
        {
            IQueryable<NotificationEntity> query = context.Notifications.Include(x => x.Attempts);
            query = query.Where(specification.Criteria);
            if (specification.OrderBy is not null)
                query = query.OrderBy(specification.OrderBy);
            else if (specification.OrderByDescending is not null)
                query = query.OrderByDescending(specification.OrderByDescending);
            return await query.ToListAsync();
        }
        public async Task<NotificationEntity?> GetByIdAsync(Guid id) => await context.Notifications.Include(
            x => x.Attempts).FirstOrDefaultAsync(x => x.Id == id);
        public async Task UpdateAsync(NotificationEntity entity)
        {
            context.Notifications.Update(entity);
            await context.SaveChangesAsync();
        }
    }
}
