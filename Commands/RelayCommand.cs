using System.Windows.Input;

namespace EMP_HRMS.Commands
{
    /// <summary>
    /// MVVM mimarisinde Command binding için kullanılan RelayCommand sınıfı.
    /// ICommand arayüzünü implemente eder; ViewModel'den View'e aksiyon iletir.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        /// <summary>
        /// RelayCommand oluşturur.
        /// </summary>
        /// <param name="execute">Komut çalıştırıldığında tetiklenecek aksiyon.</param>
        /// <param name="canExecute">Komutun aktif olup olmadığını belirleyen fonksiyon (opsiyonel).</param>
        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>CanExecute durumu değiştiğinde tetiklenir (UI güncelleme için).</summary>
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter) => _execute(parameter);
    }
}
