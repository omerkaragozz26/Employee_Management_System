using System.Windows;
using System.Windows.Input;
using EMP_HRMS.Models;
using EMP_HRMS.ViewModels;

namespace EMP_HRMS.Views
{
    public partial class EmployeeDashboardView : Window
    {
        public EmployeeDashboardView(SystemUser currentUser)
        {
            InitializeComponent();

            var vm = new EmployeeDashboardViewModel(currentUser);
            vm.LogoutRequested += () =>
            {
                var login = new LoginView();
                login.Show();
                Close();
            };
            DataContext = vm;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
            => Application.Current.Shutdown();
    }
}
