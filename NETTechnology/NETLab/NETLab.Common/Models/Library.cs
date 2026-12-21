using NETLab.Common.Interfaces;

namespace NETLab.Common.Models
{
    public delegate void SaleNotificationHandler(string message);

    public class Library
    {
        private readonly ICrudService<Book> _bookService;
        private readonly ICrudService<Magazine> _magazineService;
        private readonly ICrudService<Reader> _readerService;

        public string Name { get; set; }
        public string Address { get; set; }
        public DateTime OpenedAt { get; }

        // Статичне поле
        private static int _createdLibraries;
        public static int CreatedLibraries => _createdLibraries;

        // Статичний конструктор
        static Library()
        {
            _createdLibraries = 0;
        }

        // Подія
        public event SaleNotificationHandler? OnSale;

        // Звичайний конструктор
        public Library(
            string name,
            string address,
            ICrudService<Book> bookService,
            ICrudService<Magazine> magazineService,
            ICrudService<Reader> readerService)
        {
            Name = name;
            Address = address;
            OpenedAt = DateTime.Now;

            _bookService = bookService;
            _magazineService = magazineService;
            _readerService = readerService;

            _createdLibraries++;
        }

        // Методи роботи з книгами
        public void AddBook(Book book)
        {
            _bookService.Create(book);
        }

        public IEnumerable<Book> GetBooks()
        {
            return _bookService.ReadAll();
        }

        // Методи роботи з журналами
        public void AddMagazine(Magazine magazine)
        {
            _magazineService.Create(magazine);
        }

        public IEnumerable<Magazine> GetMagazines()
        {
            return _magazineService.ReadAll();
        }

        // Методи роботи з читачами
        public void AddReader(Reader reader)
        {
            _readerService.Create(reader);
        }

        public IEnumerable<Reader> GetReaders()
        {
            return _readerService.ReadAll();
        }

        // Метод виклику події
        public void PublishSale(string message)
        {
            OnSale?.Invoke(message);
        }

        // Статичний метод
        public static Guid GenerateId()
        {
            return Guid.NewGuid();
        }
    }
}
