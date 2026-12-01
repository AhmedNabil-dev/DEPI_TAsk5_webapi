using DEPI_Session3_Web.Domain;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DEPI_Session3_Web.Infrestraction.Interceptor
{
    public class CreatedAtInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            ApplyCreatedAt(eventData);
            return result;
        }

        public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            ApplyCreatedAt(eventData);
            return ValueTask.FromResult(result);
        }
        private static void ApplyCreatedAt(DbContextEventData eventData)
        {
            if (eventData.Context is null)
                return;

            foreach (var entry in eventData.Context.ChangeTracker.Entries())
            {
                if (entry is null || entry.State != Microsoft.EntityFrameworkCore.EntityState.Added ||
                    entry.Entity is not BaseEntity entity) continue;

                entity.CreatedAt = DateTime.UtcNow;
                entity.ModifiedAt = DateTime.UtcNow;
            }
        }
    }
}
