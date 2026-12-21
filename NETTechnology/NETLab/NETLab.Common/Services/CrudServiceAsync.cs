using NETLab.Common.Interfaces;
using System.Collections.Concurrent;
using System.Text.Json;

namespace NETLab.Common.Services
{
    public class CrudServiceAsync<T, TModel> : ICrudServiceAsync<T>
        where T : class, IIdentifiable
        where TModel : class
    {
        private readonly IRepository<TModel> _repository;

        private readonly Func<T, TModel> _toModel;
        private readonly Func<TModel, T> _toEntity;

        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public CrudServiceAsync(
            IRepository<TModel> repository,
            Func<T, TModel> toModel,
            Func<TModel, T> toEntity)
        {
            _repository = repository;
            _toModel = toModel;
            _toEntity = toEntity;
        }

        public async Task<bool> CreateAsync(T element)
        {
            await _semaphore.WaitAsync();

            try
            {
                var existing = await _repository.GetByIdAsync(element.GetId());

                if (existing != null)
                    return false;

                await _repository.AddAsync(_toModel(element));
                return await _repository.SaveChangesAsync();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<T> ReadAsync(Guid id)
        {
            var model = await _repository.GetByIdAsync(id);

            if (model == null)
                throw new KeyNotFoundException($"Element with ID {id} was not found.");

            return _toEntity(model);
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            var models = await _repository.GetAllAsync();
            return models.Select(_toEntity).ToList();
        }

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (amount < 1)
                throw new ArgumentOutOfRangeException(nameof(amount));

            var models = await _repository.GetAllAsync();

            return models
                .OrderBy(x => x.GetType().GetProperty("Id")?.GetValue(x))
                .Skip((page - 1) * amount)
                .Take(amount)
                .Select(_toEntity)
                .ToList();
        }

        public async Task<bool> UpdateAsync(T element)
        {
            var existing = await _repository.GetByIdAsync(element.GetId());

            if (existing == null)
                return false;

            await _repository.Update(_toModel(element));
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> RemoveAsync(T element)
        {
            var existing = await _repository.GetByIdAsync(element.GetId());

            if (existing == null)
                return false;

            await _repository.Delete(existing);
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> SaveAsync()
        {
            return await _repository.SaveChangesAsync();
        }
    }
}
