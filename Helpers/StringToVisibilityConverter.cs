using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace EMP_HRMS.Helpers
{
    /// <summary>
    /// String → Visibility dönüştürücüsü.
    /// Boş veya null string → Collapsed, dolu string → Visible döndürür.
    /// XAML'da Resource olarak kayıtlıdır: {StaticResource StringToVisibilityConverter}
    /// </summary>
    [ValueConversion(typeof(string), typeof(Visibility))]
    public class StringToVisibilityConverter : IValueConverter
    {
        /// <summary>XAML'dan StaticResource olarak kullanılabilmesi için Singleton.</summary>
        public static readonly StringToVisibilityConverter Instance = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => string.IsNullOrEmpty(value as string) ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
