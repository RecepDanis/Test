using System.Globalization;

namespace EntryTracker.Converters
{
    /// <summary>
    /// Boş string için false, doluysa true döner — açıklama Label'ını gizlemek için.
    /// </summary>
    public class NotEmptyConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !string.IsNullOrWhiteSpace(value as string);

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
