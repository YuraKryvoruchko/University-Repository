namespace NETLab.Common.Models
{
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


        public static Magazine CreateNew()
        {
            string[] titles =
            {
                "National Geographic",
                "Forbes Ukraine",
                "Наука і суспільство",
                "Світ фантастики",
                "Технології майбутнього",
                "Світ автомобілів",
                "IT Magazine"
            };

            string[] publishers =
            {
                "Forbes",
                "National Geographic Partners",
                "Наукова преса",
                "Світ видавництво"
            };

            return new Magazine(
                Guid.NewGuid(),
                titles[Random.Shared.Next(titles.Length)],
                Random.Shared.Next(2010, 2027),
                Random.Shared.Next(1, 13),
                publishers[Random.Shared.Next(publishers.Length)],
                Random.Shared.Next(2) == 1
            );
        }

    }
}
