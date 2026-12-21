using NETLab.Common.Interfaces;
using System.Text.Json.Serialization;

namespace NETLab.Common.Models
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
}
