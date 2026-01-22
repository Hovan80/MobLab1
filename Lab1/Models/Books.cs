using SQLite;

namespace Lab1.Models
{
    public class Books
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [NotNull, MaxLength(100)]
        public string Title { get; set; }

        [NotNull, MaxLength(100)]
        public string Author { get; set; }

        [NotNull, MaxLength(50)]
        public string Genre { get; set; }

        [NotNull]
        public int Year { get; set; }

        [NotNull]
        public int PageCount { get; set; }
    }
}
