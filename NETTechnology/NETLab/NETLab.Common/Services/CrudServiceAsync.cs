using NETLab.Common.Interfaces;
using System.Collections.Concurrent;
using System.Text.Json;

namespace NETLab.Common.Services
{
    public class CrudServiceAsync<T> : ICrudServiceAsync<T>
        where T : IIdentifiable
    {
        private readonly ConcurrentDictionary<Guid, T> _items = new();
        private readonly string _filePath;
        private readonly SemaphoreSlim _saveSemaphore = new(1, 1);

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        public CrudServiceAsync(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            _filePath = filePath;
        }

        // CREATE
        public Task<bool> CreateAsync(T element)
        {
            ArgumentNullException.ThrowIfNull(element);

            bool result = _items.TryAdd(
                element.GetId(), element);

            return Task.FromResult(result);
        }

        // READ
        public Task<T> ReadAsync(Guid id)
        {
            if (!_items.TryGetValue(id, out T? element))
            {
                throw new KeyNotFoundException(
                    $"Об'єкт з ID {id} не знайдено.");
            }

            return Task.FromResult(element);
        }

        // READ ALL
        public Task<IEnumerable<T>> ReadAllAsync()
        {
            IEnumerable<T> result = _items.Values.ToList();

            return Task.FromResult(result);
        }

        // PAGINATION
        public Task<IEnumerable<T>> ReadAllAsync(
            int page,
            int amount)
        {
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (amount < 1)
                throw new ArgumentOutOfRangeException(nameof(amount));

            IEnumerable<T> result = _items.Values
                .OrderBy(x => x.GetId())
                .Skip((page - 1) * amount)
                .Take(amount)
                .ToList();

            return Task.FromResult(result);
        }

        // UPDATE
        public Task<bool> UpdateAsync(T element)
        {
            ArgumentNullException.ThrowIfNull(element);

            Guid id = element.GetId();

            while (_items.TryGetValue(id, out T? current))
            {
                if (_items.TryUpdate(id, element, current))
                {
                    return Task.FromResult(true);
                }
            }

            return Task.FromResult(false);
        }

        // REMOVE
        public Task<bool> RemoveAsync(T element)
        {
            ArgumentNullException.ThrowIfNull(element);

            bool result = _items.TryRemove(
                element.GetId(), out _);

            return Task.FromResult(result);
        }

        // SAVE
        public async Task<bool> SaveAsync()
        {
            await _saveSemaphore.WaitAsync();

            try
            {
                string? directory = Path.GetDirectoryName(
                    Path.GetFullPath(_filePath));

                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Створюємо знімок колекції
                List<T> snapshot = _items.Values.ToList();

                // Серіалізація
                byte[] json = JsonSerializer.SerializeToUtf8Bytes(
                    snapshot, JsonOptions);

                // Асинхронний запис
                await File.WriteAllBytesAsync(_filePath, json);

                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
            finally
            {
                _saveSemaphore.Release();
            }
        }

        // IEnumerable
        public IEnumerator<T> GetEnumerator()
        {
            return _items.Values.ToList().GetEnumerator();
        }

        System.Collections.IEnumerator
            System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
