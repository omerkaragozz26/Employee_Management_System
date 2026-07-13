using System.Windows;
using System.Windows.Input;
using EMP_HRMS.Commands;
using EMP_HRMS.Helpers;
using EMP_HRMS.Models;
using Microsoft.Data.SqlClient;

namespace EMP_HRMS.ViewModels
{
    /// <summary>
    /// Giriş ekranını (LoginView) yöneten ViewModel.
    /// SYSTEM_USER tablosundaki role sütununa göre Admin/Employee ayrımı yapar.
    /// </summary>
    public class LoginViewModel : BaseViewModel
    {
        // ─── ALANLAR ─────────────────────────────────────────────────────────────
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading;

        // ─── ÖZELLİKLER ──────────────────────────────────────────────────────────

        /// <summary>Kullanıcı adı (TextBox'a bağlı).</summary>
        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        /// <summary>Şifre (PasswordBox'tan code-behind ile alınır).</summary>
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        /// <summary>Hata mesajı (kırmızı label'a bağlı).</summary>
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        /// <summary>Yükleniyor göstergesi için binding.</summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        // ─── KOMUTLAR ─────────────────────────────────────────────────────────────

        public ICommand LoginCommand { get; }

        // ─── OLAYLAR ──────────────────────────────────────────────────────────────

        /// <summary>Admin girişi başarılıysa tetiklenir. Parametre: oturum açan kullanıcı.</summary>
        public event Action<SystemUser>? AdminLoginSucceeded;

        /// <summary>Çalışan girişi başarılıysa tetiklenir.</summary>
        public event Action<SystemUser>? EmployeeLoginSucceeded;

        // ─── CONSTRUCTOR ──────────────────────────────────────────────────────────

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(
                execute: _ => ExecuteLogin(),
                canExecute: _ => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password) && !IsLoading
            );
        }

        // ─── METODLAR ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Giriş işlemini gerçekleştirir.
        /// SYSTEM_USER tablosundan kullanıcıyı doğrular ve rolüne göre yönlendirir.
        /// </summary>
        private void ExecuteLogin()
        {
            ErrorMessage = string.Empty;
            IsLoading = true;

            try
            {
                // SQL Injection'a karşı parametreli sorgu kullanılıyor.
                const string sql = @"
                    SELECT u.user_id, u.emp_id, u.username, u.role
                    FROM dbo.[SYSTEM_USER] u
                    WHERE u.username = @Username
                      AND u.password = @Password";

                var parameters = new[]
                {
                    new SqlParameter("@Username", Username.Trim()),
                    new SqlParameter("@Password", Password)
                };

                var result = DatabaseHelper.ExecuteQuery(sql, parameters);

                if (result.Rows.Count == 0)
                {
                    // Kullanıcı bulunamadı veya şifre yanlış
                    ErrorMessage = "Kullanıcı adı veya şifre hatalı!";
                    return;
                }

                var row = result.Rows[0];
                var user = new SystemUser
                {
                    UserId   = Convert.ToInt32(row["user_id"]),
                    EmpId    = row["emp_id"] == DBNull.Value ? null : Convert.ToInt32(row["emp_id"]),
                    Username = row["username"].ToString()!,
                    Role     = row["role"].ToString()!
                };

                // Role'e göre yönlendirme
                // Admin ve İK rollerini yönetici ekranına gönder
                if (user.Role == "Admin" || user.Role == "İK")
                {
                    AdminLoginSucceeded?.Invoke(user);
                }
                else // Employee ve diğer roller
                {
                    EmployeeLoginSucceeded?.Invoke(user);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Bağlantı hatası: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
