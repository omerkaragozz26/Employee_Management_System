using System.Windows;
using System.Windows.Input;
using EMP_HRMS.Models;
using EMP_HRMS.ViewModels;

namespace EMP_HRMS.Views
{
    /// <summary>
    /// LoginView için code-behind.
    /// PasswordBox değeri MVVM binding desteklemediğinden burada yönetilir.
    /// </summary>
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();

            // ViewModel olaylarını pencere açma işlemine bağla
            if (DataContext is LoginViewModel vm)
                BindViewModelEvents(vm);

            // DataContext sonradan atanabilir; bunu da yakala
            DataContextChanged += (_, _) =>
            {
                if (DataContext is LoginViewModel vm2)
                    BindViewModelEvents(vm2);
            };
        }

        private void BindViewModelEvents(LoginViewModel vm)
        {
            vm.AdminLoginSucceeded    += OnAdminLoginSucceeded;
            vm.EmployeeLoginSucceeded += OnEmployeeLoginSucceeded;
        }

        // ── Başarılı Admin girişi ─────────────────────────────────────────────
        private void OnAdminLoginSucceeded(SystemUser user)
        {
            var dashboard = new AdminDashboardView(user);
            dashboard.Show();
            Close();
        }

        // ── Başarılı Employee girişi ─────────────────────────────────────────
        private void OnEmployeeLoginSucceeded(SystemUser user)
        {
            var dashboard = new EmployeeDashboardView(user);
            dashboard.Show();
            Close();
        }

        // ── PasswordBox değişince ViewModel'e aktar ─────────────────────────
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = PasswordBox.Password;
        }

        // ── Pencere sürükleme ────────────────────────────────────────────────
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        // ── Kapat butonu ─────────────────────────────────────────────────────
        private void CloseButton_Click(object sender, RoutedEventArgs e)
            => Application.Current.Shutdown();
    }
}
