using EMP_HRMS.Models;
using EMP_HRMS.ViewModels;
using System.Windows.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using EMP_HRMS.Commands;
using EMP_HRMS.Helpers;
using Microsoft.Data.SqlClient;
using System;

namespace EMP_HRMS.ViewModels
{
    /// <summary>
    /// Çalışan (Employee) Dashboard ekranını yöneten ViewModel.
    /// Yalnızca giriş yapan kişinin kendi bilgilerini gösterir.
    /// </summary>
    public class EmployeeDashboardViewModel : BaseViewModel
    {
        private Employee? _currentEmployee;
        private string _currentUserName = string.Empty;
        private string _statusMessage = string.Empty;
        private string _currentView = "Dashboard"; // Varsayılan görünüm (iç key)
        private string _currentViewTitle = "Ana Sayfa"; // Türkçe başlık
        private decimal _leaveBalance = 15; // Örn: Varsayılan 15 gün
        private string _nextSalaryDate = string.Empty;

        public string CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string CurrentViewTitle
        {
            get => _currentViewTitle;
            set => SetProperty(ref _currentViewTitle, value);
        }

        // Navigasyon anahtarını Türkçe başlığa çeviren yardımcı
        private static readonly Dictionary<string, string> _viewTitles = new()
        {
            { "Dashboard",     "🏠 Ana Sayfa" },
            { "Leaves",        "📋 İzin Taleplerim" },
            { "Payroll",       "💰 Maaş ve Bordro" },
            { "Schedule",      "📅 Çalışma Takvimim" },
            { "Announcements", "📢 Duyurular" }
        };

        public ObservableCollection<Payroll> Payrolls { get; } = new();
        public ObservableCollection<Leave> Leaves { get; } = new();
        public ObservableCollection<string> Announcements { get; } = new();

        // Yeni İzin Talebi Özellikleri
        private string _newLeaveType = "Yıllık İzin";
        private DateTime _newLeaveStartDate = DateTime.Now.AddDays(1);
        private DateTime _newLeaveEndDate = DateTime.Now.AddDays(2);

        public string NewLeaveType { get => _newLeaveType; set => SetProperty(ref _newLeaveType, value); }
        public DateTime NewLeaveStartDate { get => _newLeaveStartDate; set => SetProperty(ref _newLeaveStartDate, value); }
        public DateTime NewLeaveEndDate { get => _newLeaveEndDate; set => SetProperty(ref _newLeaveEndDate, value); }

        public decimal LeaveBalance { get => _leaveBalance; set => SetProperty(ref _leaveBalance, value); }
        public string NextSalaryDate { get => _nextSalaryDate; set => SetProperty(ref _nextSalaryDate, value); }

        public Employee? CurrentEmployee
        {
            get => _currentEmployee;
            set => SetProperty(ref _currentEmployee, value);
        }

        public string CurrentUserName
        {
            get => _currentUserName;
            set => SetProperty(ref _currentUserName, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand LogoutCommand { get; }
        public ICommand RequestLeaveCommand { get; }
        public ICommand NavigateCommand { get; }

        /// <summary>Çıkış yapıldığında tetiklenir.</summary>
        public event Action? LogoutRequested;

        public EmployeeDashboardViewModel(SystemUser currentUser)
        {
            CurrentUserName = currentUser.Username;
            LogoutCommand = new RelayCommand(_ => LogoutRequested?.Invoke());
            RequestLeaveCommand = new RelayCommand(_ => RequestLeave());
            NavigateCommand = new RelayCommand(p =>
            {
                var key = p?.ToString() ?? "Dashboard";
                CurrentView = key;
                CurrentViewTitle = _viewTitles.TryGetValue(key, out var title) ? title : key;
            });

            if (currentUser.EmpId.HasValue)
            {
                LoadEmployeeInfo(currentUser.EmpId.Value);
                LoadPayrolls(currentUser.EmpId.Value);
                LoadLeaves(currentUser.EmpId.Value);
                LoadAnnouncements();
                CalculateDashboardStats();
            }
        }

        /// <summary>
        /// Giriş yapan çalışanın kendi profilini yükler.
        /// </summary>
        private void LoadEmployeeInfo(int empId)
        {
            try
            {
                const string sql = @"
                    SELECT e.*, d.name AS department_name, p.title AS position_title, 
                           s.shift_name, s.start_time, s.end_time
                    FROM dbo.EMPLOYEE e
                    LEFT JOIN dbo.DEPARTMENT d ON e.department_id = d.department_id
                    LEFT JOIN dbo.POSITION   p ON e.position_id   = p.position_id
                    LEFT JOIN dbo.SHIFT      s ON e.shift_id       = s.shift_id
                    WHERE e.emp_id = @EmpId";

                var parameters = new[] { new SqlParameter("@EmpId", empId) };
                var table = DatabaseHelper.ExecuteQuery(sql, parameters);

                if (table.Rows.Count > 0)
                {
                    var row = table.Rows[0];
                    CurrentEmployee = new Employee
                    {
                        EmpId          = Convert.ToInt32(row["emp_id"]),
                        FirstName      = row["first_name"].ToString()!,
                        LastName       = row["last_name"].ToString()!,
                        Phone          = row["phone"]    == DBNull.Value ? null : row["phone"].ToString(),
                        Email          = row["email"]    == DBNull.Value ? null : row["email"].ToString(),
                        Address        = row["address"]  == DBNull.Value ? null : row["address"].ToString(),
                        HireDate       = row["hire_date"]== DBNull.Value ? null : Convert.ToDateTime(row["hire_date"]),
                        Salary         = row["salary"]   == DBNull.Value ? null : Convert.ToDecimal(row["salary"]),
                        DepartmentName = row["department_name"] == DBNull.Value ? null : row["department_name"].ToString(),
                        PositionTitle  = row["position_title"]  == DBNull.Value ? null : row["position_title"].ToString(),
                        ShiftName      = row["shift_name"]      == DBNull.Value ? null : row["shift_name"].ToString(),
                        ShiftStartTime = row["start_time"]      == DBNull.Value ? null : ((TimeSpan)row["start_time"]).ToString(@"hh\:mm"),
                        ShiftEndTime   = row["end_time"]        == DBNull.Value ? null : ((TimeSpan)row["end_time"]).ToString(@"hh\:mm")
                    };
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Hata: {ex.Message}";
            }
        }

        private void LoadPayrolls(int empId)
        {
            try
            {
                Payrolls.Clear();
                const string sql = "SELECT * FROM dbo.PAYROLL WHERE emp_id = @EmpId ORDER BY pay_month DESC";
                var table = DatabaseHelper.ExecuteQuery(sql, [new SqlParameter("@EmpId", empId)]);
                foreach (System.Data.DataRow row in table.Rows)
                {
                    Payrolls.Add(new Payroll
                    {
                        PayrollId = (int)row["payroll_id"],
                        PayMonth = row["pay_month"].ToString()!,
                        WorkedDays = (int)row["worked_days"],
                        NetPaid = (decimal)row["net_paid"],
                        Bonus = (decimal)row["bonus"]
                    });
                }
            }
            catch { }
        }

        private void LoadLeaves(int empId)
        {
            try
            {
                Leaves.Clear();
                const string sql = "SELECT * FROM dbo.LEAVE WHERE emp_id = @EmpId ORDER BY start_date DESC";
                var table = DatabaseHelper.ExecuteQuery(sql, [new SqlParameter("@EmpId", empId)]);
                foreach (System.Data.DataRow row in table.Rows)
                {
                    Leaves.Add(new Leave
                    {
                        LeaveId = (int)row["leave_id"],
                        LeaveType = row["type"].ToString()!,
                        StartDate = (DateTime)row["start_date"],
                        EndDate = (DateTime)row["end_date"],
                        Status = row["status"].ToString()!
                    });
                }
            }
            catch { }
        }

        private void LoadAnnouncements()
        {
            Announcements.Clear();
            Announcements.Add("📢 Yeni İK portalımız yayına girdi!");
            Announcements.Add("🎉 Bu ayın en iyi çalışanı: " + CurrentUserName);
            Announcements.Add("☕ Yarın sabah 09:30'da ofis mutfağında kahvaltı var.");
        }

        private void CalculateDashboardStats()
        {
            // Kalan İzin (Statik bir hesaptan başla, onaylı izinleri düş)
            decimal usedLeaves = Leaves.Where(l => l.Status == "Onaylandı").Sum(l => l.DurationDays);
            LeaveBalance = 15 - usedLeaves;

            // Sıradaki Maaş Tarihi
            DateTime next = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1);
            NextSalaryDate = next.ToString("dd MMMM yyyy");
        }

        private void RequestLeave()
        {
            if (CurrentEmployee == null) return;
            try
            {
                const string sql = "INSERT INTO dbo.LEAVE (emp_id, type, start_date, end_date, status) VALUES (@EmpId, @Type, @Start, @End, @Status)";
                DatabaseHelper.ExecuteNonQuery(sql, [
                    new SqlParameter("@EmpId", CurrentEmployee.EmpId),
                    new SqlParameter("@Type", NewLeaveType),
                    new SqlParameter("@Start", NewLeaveStartDate),
                    new SqlParameter("@End", NewLeaveEndDate),
                    new SqlParameter("@Status", "Beklemede")
                ]);
                StatusMessage = "✓ İzin talebiniz iletildi.";
                LoadLeaves(CurrentEmployee.EmpId);
            }
            catch (Exception ex) { StatusMessage = "Hata: " + ex.Message; }
        }
    }
}
