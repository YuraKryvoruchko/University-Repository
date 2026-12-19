using System.Drawing;

namespace NETLab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("==================================");
            Console.WriteLine("       БІБЛІОТЕЧНА СИСТЕМА");
            Console.WriteLine("==================================");

            // Створення CRUD-сервісів
            ICrudService<Book> books = new CrudService<Book>();

            ICrudService<Magazine> magazines =
                new CrudService<Magazine>();

            ICrudService<Reader> readers =
                new CrudService<Reader>();

            // Створення бібліотеки
            Library library = new Library(
                "Центральна бібліотека",
                "м. Полтава",
                books,
                magazines,
                readers);

            // Підписка на подію
            library.OnSale += message =>
            {
                Console.WriteLine($"ПОДІЯ: {message}");
            };

            // Створення книг
            Book book1 = new Book(
                Library.GenerateId(),
                "Кобзар",
                1840,
                "Тарас Шевченко",
                240,
                "Поезія");

            Book book2 = new Book(
                Library.GenerateId(),
                "Тіні забутих предків",
                1911,
                "Михайло Коцюбинський",
                160,
                "Повість");

            Book book3 = new Book(
                Library.GenerateId(),
                "Колонія",
                2022,
                "Макс Кідрук",
                904,
                "Наукова фантастика");

            Book book4 = new Book(
                Library.GenerateId(),
                "Зазирни у мої сни",
                2016,
                "Макс Кідрук",
                512,
                "Трилер");

            Book book5 = new Book(
                Library.GenerateId(),
                "Воно",
                1986,
                "Стівен Кінг",
                1200,
                "Жахи");

            Book book6 = new Book(
                Library.GenerateId(),
                "Зелена миля",
                1996,
                "Стівен Кінг",
                432,
                "Драма");

            // Створення журналів
            Magazine magazine1 = new Magazine(
                Library.GenerateId(),
                "Наука і суспільство",
                2025,
                3,
                "Наукова преса",
                true);

            Magazine magazine2 = new Magazine(
                Library.GenerateId(),
                "National Geographic",
                2025,
                5,
                "National Geographic Partners",
                true);

            Magazine magazine3 = new Magazine(
                Library.GenerateId(),
                "Forbes Ukraine",
                2025,
                8,
                "Forbes",
                true);

            Magazine magazine4 = new Magazine(
                Library.GenerateId(),
                "Світ фантастики",
                2025,
                2,
                "Фантастичне видавництво",
                false);

            // Створення читачів
            Reader reader1 = new Reader(
                Library.GenerateId(),
                "Іван Петренко",
                "ivan@example.com");

            Reader reader2 = new Reader(
                Library.GenerateId(),
                "Олександр Коваленко",
                "oleksandr@example.com");

            Reader reader3 = new Reader(
                Library.GenerateId(),
                "Марія Шевченко",
                "maria@example.com");

            Reader reader4 = new Reader(
                Library.GenerateId(),
                "Андрій Бондаренко",
                "andrii@example.com");

            Reader reader5 = new Reader(
                Library.GenerateId(),
                "Анна Мельник",
                "anna@example.com");

            // ==================================
            // READ
            // ==================================

            Console.WriteLine("\n1. CREATE — Додавання об'єктів");

            // Додавання книг
            Book[] bookList =
            {
                book1,
                book2,
                book3,
                book4,
                book5,
                book6
            };

            foreach (Book book in bookList)
            {
                library.AddBook(book);
            }

            // Додавання журналів
            Magazine[] magazineList =
            {
                magazine1,
                magazine2,
                magazine3,
                magazine4
            };

            foreach (Magazine magazine in magazineList)
            {
                library.AddMagazine(magazine);
            }

            // Додавання читачів
            Reader[] readerList =
            {
                reader1,
                reader2,
                reader3,
                reader4,
                reader5
            };

            foreach (Reader reader in readerList)
            {
                library.AddReader(reader);
            }

            // Додавання книг до читацьких списків
            reader1.TryAddItem(book1);
            reader1.TryAddItem(book3);

            reader2.TryAddItem(book5);

            reader3.TryAddItem(book4);

            reader4.TryAddItem(book6);

            reader5.TryAddItem(book2);

            // Виведення статистики
            Console.WriteLine($"Додано книг: {books.ReadAll().Count()}");
            Console.WriteLine($"Додано журналів: {magazines.ReadAll().Count()}");
            Console.WriteLine($"Додано читачів: {readers.ReadAll().Count()}");

            // ==================================
            // READ
            // ==================================

            Console.WriteLine("\n2. READ — Перегляд об'єктів");

            // Виведення книг
            Console.WriteLine("\n--- КНИГИ ---");

            foreach (Book book in books.ReadAll())
            {
                Console.WriteLine(
                    $"{book.Title} | {book.Author} | " +
                    $"{book.YearPublished} | {book.Genre}");
            }

            // Виведення журналів
            Console.WriteLine("\n--- ЖУРНАЛИ ---");

            foreach (Magazine magazine in magazines.ReadAll())
            {
                Console.WriteLine(
                    $"{magazine.Title} | " +
                    $"Видавець: {magazine.Publisher} | " +
                    $"Випуск №{magazine.IssueNumber}");
            }

            // Виведення читачів
            Console.WriteLine("\n--- ЧИТАЧІ ---");

            foreach (Reader reader in readers.ReadAll())
            {
                Console.WriteLine(
                    $"{reader.FullName} | {reader.Email}");

                Console.WriteLine(
                    $"Книг на руках: {reader.GetLibraryItems().Count()}");
            }

            // ==================================
            // UPDATE
            // ==================================

            Console.WriteLine("\n3. UPDATE — Оновлення об'єкта");

            book1.Genre = "Українська класика";

            books.Update(book1);

            Console.WriteLine(
                $"Оновлений жанр: {books.Read(book1.Id).Genre}");

            // ==================================
            // DELETE
            // ==================================

            Console.WriteLine("\n4. DELETE — Видалення об'єкта");

            books.Remove(book2);

            Console.WriteLine(
                $"Кількість книг після видалення: " +
                $"{books.ReadAll().Count()}");

            // ==================================
            // SAVE
            // ==================================

            Console.WriteLine("\n5. SAVE — Збереження даних");

            string dataDirectory = Path.Combine(
                AppContext.BaseDirectory,
                "data");

            string booksPath = Path.Combine(
                dataDirectory,
                "books.json");

            books.Save(booksPath);

            Console.WriteLine(
                $"Дані збережено у файл: {booksPath}");

            // ==================================
            // LOAD
            // ==================================

            Console.WriteLine("\n6. LOAD — Завантаження даних");

            ICrudService<Book> restoredBooks =
                new CrudService<Book>();

            restoredBooks.Load(booksPath);

            Console.WriteLine(
                $"Завантажено книг: " +
                $"{restoredBooks.ReadAll().Count()}");

            foreach (Book book in restoredBooks.ReadAll())
            {
                Console.WriteLine(book.Title);
            }

            // ==================================
            // ДОДАТКОВІ МОЖЛИВОСТІ
            // ==================================

            Console.WriteLine(
                "\n7. Додаткові можливості ООП");

            // Використання методу розширення
            reader1.SendMessage(
                "Ваше читацьке посвідчення активне.");

            // Виклик події
            library.PublishSale(
                "Тиждень нових надходжень розпочато!");

            // Використання статичного поля
            Console.WriteLine(
                $"Створено бібліотек: {Library.CreatedLibraries}");

            Console.WriteLine("\n==================================");
            Console.WriteLine("      ПРОГРАМУ ЗАВЕРШЕНО");
            Console.WriteLine("==================================");
        }
    }
}
