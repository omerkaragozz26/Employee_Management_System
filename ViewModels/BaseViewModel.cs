using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EMP_HRMS.ViewModels
{
    /// <summary>
    /// Tüm ViewModel sınıflarının türediği temel sınıf.
    /// INotifyPropertyChanged arayüzünü implemente eder; özellik değişikliklerini
    /// WPF Binding sistemine bildirir.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Özellik değişikliğini UI'ya bildirir.
        /// </summary>
        /// <param name="propertyName">Değişen özelliğin adı (otomatik doldurulur).</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>
        /// Özelliğin değerini günceller; değer farklıysa OnPropertyChanged'i tetikler.
        /// </summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
