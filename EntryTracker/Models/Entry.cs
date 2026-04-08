using SQLite;

namespace EntryTracker.Models
{
    public class Entry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        // Dönemi tutar: "yyyy-MM" formatında (15'inden 15'ine)
        public string Period { get; set; } = string.Empty;
    }
}
