using NETLab.Common.Interfaces;
using System.Text.Json;

namespace NETLab.Common.Services
{
    public class CrudService<T> : ICrudService<T>
        where T : IIdentifiable
    {
        private readonly Dictionary<Guid, T> _items = new();

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        // Статичний конструктор
        static CrudService()
        {
            // Ініціалізація статичних параметрів
        }

        // CREATE
        public void Create(T element)
        {
            ArgumentNullException.ThrowIfNull(element);

            Guid id = element.GetId();

            if (_items.ContainsKey(id))
            {
                throw new InvalidOperationException(
                    "Об'єкт із таким ID вже існує.");
            }

            _items.Add(id, element);
        }

        // READ
        public T Read(Guid id)
        {
            if (!_items.TryGetValue(id, out T? element))
            {
                throw new KeyNotFoundException(
                    "Об'єкт не знайдено.");
            }

            return element;
        }

        // READ ALL
        public IEnumerable<T> ReadAll()
        {
            return _items.Values.ToList();
        }

        // UPDATE
        public void Update(T element)
        {
            ArgumentNullException.ThrowIfNull(element);

            Guid id = element.GetId();

            if (!_items.ContainsKey(id))
            {
                throw new KeyNotFoundException(
                    "Об'єкт для оновлення не знайдено.");
            }

            _items[id] = element;
        }

        // DELETE
        public void Remove(T element)
        {
            ArgumentNullException.ThrowIfNull(element);

            if (!_items.Remove(element.GetId()))
            {
                throw new KeyNotFoundException(
                    "Об'єкт для видалення не знайдено.");
            }
        }

        // SAVE — серіалізація у JSON
        public void Save(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            string? directory = Path.GetDirectoryName(
                Path.GetFullPath(filePath));

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(
                _items.Values.ToList(), JsonOptions);

            File.WriteAllText(filePath, json);
        }

        // LOAD — десеріалізація з JSON
        public void Load(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "Файл не знайдено.", filePath);
            }

            string json = File.ReadAllText(filePath);

            List<T> loadedItems =
                JsonSerializer.Deserialize<List<T>>(
                    json, JsonOptions) ?? new List<T>();

            var newItems = new Dictionary<Guid, T>();

            foreach (T item in loadedItems)
            {
                if (item != null)
                {
                    if (!newItems.TryAdd(item.GetId(), item))
                    {
                        throw new InvalidDataException(
                            "Файл містить повторювані ID.");
                    }
                }
            }

            _items.Clear();

            foreach (var item in newItems)
            {
                _items.Add(item.Key, item.Value);
            }
        }
    }
}
