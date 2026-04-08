using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using EntryTracker.Models;
using EntryTracker.Services;

namespace EntryTracker.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db = new();
        private DateTime _periodDate = DateTime.Today;

        public ObservableCollection<Entry> Entries { get; } = new();

        private string _currentPeriod = string.Empty;
        public string CurrentPeriod
        {
            get => _currentPeriod;
            set { _currentPeriod = value; OnPropertyChanged(); }
        }

        private decimal _totalAmount;
        public decimal TotalAmount
        {
            get => _totalAmount;
            set { _totalAmount = value; OnPropertyChanged(); }
        }

        public ICommand LoadCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand PrevPeriodCommand { get; }
        public ICommand NextPeriodCommand { get; }

        public MainViewModel()
        {
            LoadCommand    = new Command(async () => await LoadEntriesAsync());
            DeleteCommand  = new Command<Entry>(async e => await DeleteEntryAsync(e));
            PrevPeriodCommand = new Command(async () =>
            {
                _periodDate = _periodDate.AddMonths(-1);
                await LoadEntriesAsync();
            });
            NextPeriodCommand = new Command(async () =>
            {
                _periodDate = _periodDate.AddMonths(1);
                await LoadEntriesAsync();
            });

            // İlk yükleme
            LoadCommand.Execute(null);
        }

        public async Task LoadEntriesAsync()
        {
            var period = DatabaseService.GetPeriod(_periodDate);
            CurrentPeriod = DatabaseService.GetPeriodLabel(period);

            var list = await _db.GetEntriesAsync(period);
            Entries.Clear();
            foreach (var item in list)
                Entries.Add(item);

            TotalAmount = Entries.Sum(e => e.Amount);
        }

        private async Task DeleteEntryAsync(Entry entry)
        {
            bool confirm = await Application.Current!.MainPage!.DisplayAlert(
                "Sil", $"'{entry.Title}' silinsin mi?", "Evet", "Hayır");
            if (!confirm) return;

            await _db.DeleteEntryAsync(entry);
            await LoadEntriesAsync();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
