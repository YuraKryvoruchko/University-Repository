namespace NETLab.Common.Models
{
    // Клас Book успадковується від LibraryItem
    public class Book : LibraryItem
    {
        public string Author { get; set; }
        public int Pages { get; set; }
        public string Genre { get; set; }
        public Loan? Loan { get; set; }

        // Конструктор
        public Book(
            Guid id,
            string title,
            int yearPublished,
            string author,
            int pages,
            string genre)
            : base(id, title, yearPublished)
        {
            Author = author;
            Pages = pages;
            Genre = genre;
        }

        public static Book CreateNew()
        {
            string[] titles =
            {
                "Колонія",
                "Зазирни у мої сни",
                "Не озирайся і мовчи",
                "Воно",
                "Зелена миля",
                "Сяйво",
                "Кобзар",
                "Тигролови",
                "1984",
                "Дюна"
            };

            string[] authors =
            {
                "Макс Кідрук",
                "Стівен Кінг",
                "Тарас Шевченко",
                "Іван Багряний",
                "Джордж Орвелл",
                "Френк Герберт"
            };

            string[] genres =
            {
                "Фантастика",
                "Трилер",
                "Жахи",
                "Драма",
                "Пригоди",
                "Антиутопія"
            };

            return new Book(
                Guid.NewGuid(),
                titles[Random.Shared.Next(titles.Length)],
                Random.Shared.Next(1950, 2027),
                authors[Random.Shared.Next(authors.Length)],
                Random.Shared.Next(100, 1200),
                genres[Random.Shared.Next(genres.Length)]
            );
        }
        }
}
