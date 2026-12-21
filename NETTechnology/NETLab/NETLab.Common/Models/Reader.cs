using NETLab.Common.Interfaces;

namespace NETLab.Common.Models
{
    public class Reader : IIdentifiable
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime RegisteredAt { get; set; }
        public List<LibraryItem> BorrowedItems { get; set; } = new();
        public List<Loan> Loans { get; set; } = new();

        // Конструктор
        public Reader(Guid id, string fullName, string email)
        {
            Id = id;
            FullName = fullName;
            Email = email;
            RegisteredAt = DateTime.Now;
        }

        public Guid GetId()
        {
            return Id;
        }

        // Метод перевірки наявності книги
        public bool IsContainsItem(LibraryItem item)
        {
            return BorrowedItems.Any(x => x.Id == item.Id);
        }

        // Метод додавання книги читачу
        public bool TryAddItem(LibraryItem item)
        {
            if (IsContainsItem(item))
            {
                return false;
            }

            BorrowedItems.Add(item);

            return true;
        }

        public IEnumerable<LibraryItem> GetLibraryItems()
        {
            return BorrowedItems.ToList();
        }


        public static Reader CreateNew()
        {
            string[] firstNames =
            {
                "Іван", "Олександр", "Андрій",
                "Марія", "Анна", "Олена",
                "Дмитро", "Максим", "Софія"
            };

            string[] lastNames =
            {
                "Петренко", "Коваленко", "Шевченко",
                "Бондаренко", "Мельник", "Ткаченко"
            };

            string fullName =
                $"{firstNames[Random.Shared.Next(firstNames.Length)]} " +
                $"{lastNames[Random.Shared.Next(lastNames.Length)]}";

            string email = $"reader{Guid.NewGuid():N}@example.com";

            return new Reader(
                Guid.NewGuid(),
                fullName,
                email
            );
        }
    }
}
