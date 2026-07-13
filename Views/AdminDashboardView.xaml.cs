using System.Windows;
using System.Windows.Input;
using EMP_HRMS.Models;
using EMP_HRMS.ViewModels;

namespace EMP_HRMS.Views
{
    /// <summary>
    /// AdminDashboardView code-behind.
    /// Pencere kontrolleri ve ViewModel olaylarını yönetir.
    /// </summary>
    public partial class AdminDashboardView : Window
    {
        public AdminDashboardView(SystemUser currentUser)
        {
            InitializeComponent();

            var vm = new AdminDashboardViewModel(currentUser);
            vm.LogoutRequested += () =>
            {
                // Çıkış: Login ekranına geri dön
                var login = new LoginView();
                login.Show();
                Close();
            };
            DataContext = vm;
        }

        // Pencere sürükleme
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState.Minimized;

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

        private void CloseButton_Click(object sender, RoutedEventArgs e)
            => Application.Current.Shutdown();
    }
}
