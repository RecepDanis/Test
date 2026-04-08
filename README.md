# EntryTracker — Aylık Giriş Takip Uygulaması

.NET MAUI + SQLite ile Android için aylık (15'inden 15'ine) giriş takip uygulaması.

## Özellikler
- ✅ Her ayın 15'inden bir sonraki ayın 15'ine dönem mantığı
- ✅ Giriş ekleme, düzenleme, silme
- ✅ Dönem toplam tutar
- ✅ ◀ ▶ butonlarıyla dönemler arası gezinme
- ✅ Sola kaydırarak silme (SwipeView)

## Kurulum

1. Visual Studio 2022 (17.8+) ile açın → `EntryTracker.sln`
2. NuGet paketleri otomatik indirilir
3. Android emülatörü veya fiziksel telefon seçin → Çalıştır (F5)

## Gereksinimler
- .NET 8 SDK
- .NET MAUI iş yükü (`dotnet workload install maui`)
- Android SDK (API 21+)

## Proje Yapısı
```
EntryTracker/
├── Models/
│   └── Entry.cs              # SQLite model
├── Services/
│   └── DatabaseService.cs    # CRUD + dönem hesaplama
├── ViewModels/
│   └── MainViewModel.cs      # Liste sayfası VM
├── Views/
│   ├── MainPage.xaml/.cs     # Ana liste sayfası
│   └── EntryFormPage.xaml/.cs# Ekleme/düzenleme formu
└── Converters/
    └── NotEmptyConverter.cs  # Boş string kontrolü
```
