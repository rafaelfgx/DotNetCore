using DotNetCore.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DotNetCore.EntityFrameworkCore;

public class EFCommandRepository<T>(DbContext context) : ICommandRepository<T> where T : class
{
    private DbSet<T> Set => context.CommandSet<T>();

    public void Add(T item) => Set.Add(item);

    public Task AddAsync(T item) => Set.AddAsync(item).AsTask();

    public void AddRange(IEnumerable<T> items) => Set.AddRange(items);

    public Task AddRangeAsync(IEnumerable<T> items) => Set.AddRangeAsync(items);

    public void Delete(object key) => Remove(Set.Find(key));

    public void Delete(Expression<Func<T, bool>> where) => Set.RemoveRange(Set.Where(where));

    public void Delete(IEnumerable<T> items) => Set.RemoveRange(items);

    public async Task DeleteAsync(object key) => Remove(await Set.FindAsync(key).ConfigureAwait(false));

    public async Task DeleteAsync(Expression<Func<T, bool>> where) => Set.RemoveRange(await Set.Where(where).ToListAsync().ConfigureAwait(false));

    public Task DeleteAsync(IEnumerable<T> items)
    {
        Delete(items);

        return Task.CompletedTask;
    }

    public void Update(T item) => Replace(Set.Find(context.PrimaryKeyValues<T>(item)), item);

    public async Task UpdateAsync(T item) => Replace(await Set.FindAsync(context.PrimaryKeyValues<T>(item)).ConfigureAwait(false), item);

    public void UpdatePartial(object item) => SetValues(Set.Find(context.PrimaryKeyValues<T>(item)), item);

    public async Task UpdatePartialAsync(object item) => SetValues(await Set.FindAsync(context.PrimaryKeyValues<T>(item)).ConfigureAwait(false), item);

    public void UpdateRange(IEnumerable<T> items) => Set.UpdateRange(items);

    public Task UpdateRangeAsync(IEnumerable<T> items)
    {
        UpdateRange(items);

        return Task.CompletedTask;
    }

    private void Remove(T entity)
    {
        if (entity is null) return;

        Set.Remove(entity);
    }

    private void Replace(T entity, T item)
    {
        if (entity is null) return;

        context.Entry(entity).State = EntityState.Detached;

        context.Update(item);
    }

    private void SetValues(T entity, object item)
    {
        if (entity is null) return;

        var entry = context.Entry(entity);

        entry.CurrentValues.SetValues(item);

        foreach (var navigation in entry.Metadata.GetNavigations())
        {
            if (navigation.IsOnDependent || navigation.IsCollection || !navigation.ForeignKey.IsOwnership) continue;

            var property = item.GetType().GetProperty(navigation.Name);

            if (property is null) continue;

            entry.Reference(navigation.Name).TargetEntry?.CurrentValues.SetValues(property.GetValue(item));
        }
    }
}
