using SQLite;
using EntryTracker.Models;

namespace EntryTracker.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;

        public async Task InitAsync()
        {
            if (_db is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "entries.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<Entry>();
        }

        /// <summary>
        /// Her ayın 15'inden bir sonraki ayın 15'ine kadar olan dönemi döndürür.
        /// Gün &lt; 15 ise önceki ay, gün &gt;= 15 ise bu ay "yyyy-MM" formatında.
        /// </summary>
        public static string GetPeriod(DateTime date)
        {
            return date.Day < 15
                ? date.AddMonths(-1).ToString("yyyy-MM")
                : date.ToString("yyyy-MM");
        }

        /// <summary>
        /// Dönem etiketini oluşturur: "15 Mart - 15 Nisan 2024"
        /// </summary>
        public static string GetPeriodLabel(string period)
        {
            var date = DateTime.ParseExact(period, "yyyy-MM",
                System.Globalization.CultureInfo.InvariantCulture);
            return $"15 {date:MMMM} - 15 {date.AddMonths(1):MMMM yyyy}";
        }

        public async Task<List<Entry>> GetEntriesAsync(string period)
        {
            await InitAsync();
            return await _db!.Table<Entry>()
                              .Where(e => e.Period == period)
                              .OrderByDescending(e => e.Date)
                              .ToListAsync();
        }

        public async Task<int> AddEntryAsync(Entry entry)
        {
            await InitAsync();
            entry.Period = GetPeriod(entry.Date);
            return await _db!.InsertAsync(entry);
        }

        public async Task<int> UpdateEntryAsync(Entry entry)
        {
            await InitAsync();
            entry.Period = GetPeriod(entry.Date);
            return await _db!.UpdateAsync(entry);
        }

        public async Task<int> DeleteEntryAsync(Entry entry)
        {
            await InitAsync();
            return await _db!.DeleteAsync(entry);
        }
    }
}
