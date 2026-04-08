using EntryTracker.Models;
using EntryTracker.Services;
using EntryTracker.ViewModels;

namespace EntryTracker.Views
{
    public partial class EntryFormPage : ContentPage
    {
        private readonly DatabaseService _db = new();
        private readonly MainViewModel _parentVm;
        private readonly Entry _entry;
        private readonly bool _isNew;

        public EntryFormPage(Entry? entry, MainViewModel parentVm)
        {
            InitializeComponent();
            _parentVm = parentVm;
            _isNew = entry is null;
            _entry = entry ?? new Entry { Date = DateTime.Today };

            Title = _isNew ? "Yeni Giriş" : "Girişi Düzenle";
            SaveButton.Text = _isNew ? "Ekle" : "Güncelle";

            TitleEntry.Text  = _entry.Title;
            DescEntry.Text   = _entry.Description;
            AmountEntry.Text = _entry.Amount > 0 ? _entry.Amount.ToString() : string.Empty;
            DatePicker.Date  = _entry.Date;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text))
            {
                await DisplayAlert("Hata", "Başlık zorunludur.", "Tamam");
                return;
            }

            if (!decimal.TryParse(AmountEntry.Text, out var amount) || amount < 0)
            {
                await DisplayAlert("Hata", "Geçerli bir tutar girin.", "Tamam");
                return;
            }

            _entry.Title       = TitleEntry.Text.Trim();
            _entry.Description = DescEntry.Text?.Trim() ?? string.Empty;
            _entry.Amount      = amount;
            _entry.Date        = DatePicker.Date;

            if (_isNew)
                await _db.AddEntryAsync(_entry);
            else
                await _db.UpdateEntryAsync(_entry);

            await _parentVm.LoadEntriesAsync();
            await Navigation.PopAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e) =>
            await Navigation.PopAsync();
    }
}
