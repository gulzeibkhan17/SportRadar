using SportRadar.Application.Interfaces;
using System.Collections.Concurrent;

namespace SportRadar.Application.Services
{
    public class InMemoryRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ConcurrentBag<T> _data = new();

        public Task AddAsync(T entity)
        {
            _data.Add(entity);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<T>> GetAllAsync() => Task.FromResult<IEnumerable<T>>(_data);

        public Task ClearAsync()
        {
            while (!_data.IsEmpty) _data.TryTake(out _);
            return Task.CompletedTask;
        }
    }
}
