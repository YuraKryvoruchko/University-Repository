using System.Text.Json.Serialization;

namespace NETLab1
{

    // Базовий абстрактний клас
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$itemType")]
    [JsonDerivedType(typeof(Book), "book")]
    [JsonDerivedType(typeof(Magazine), "magazine")]
    public abstract class LibraryItem : IIdentifiable
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public int YearPublished { get; set; }

        // Конструктор
        protected LibraryItem(
            Guid id,
            string title,
            int yearPublished)
        {
            Id = id;
            Title = title;
            YearPublished = yearPublished;
        }

        public Guid GetId()
        {
            return Id;
        }

        public override string ToString()
        {
            return $"{Title} ({YearPublished})";
        }
    }

    // Клас Book успадковується від LibraryItem
    public class Book : LibraryItem
    {
        public string Author { get; set; }
        public int Pages { get; set; }
        public string Genre { get; set; }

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
    }

    // Клас Magazine також успадковується від LibraryItem
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string Publisher { get; set; }
        public bool IsMonthly { get; set; }

        // Конструктор
        public Magazine(
            Guid id,
            string title,
            int yearPublished,
            int issueNumber,
            string publisher,
            bool isMonthly)
            : base(id, title, yearPublished)
        {
            IssueNumber = issueNumber;
            Publisher = publisher;
            IsMonthly = isMonthly;
        }
    }
}
