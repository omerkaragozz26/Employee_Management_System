using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using EMP_HRMS.Commands;
using EMP_HRMS.Helpers;
using EMP_HRMS.Models;
using Microsoft.Data.SqlClient;

namespace EMP_HRMS.ViewModels
{
    /// <summary>
    /// Admin Dashboard ekranını yöneten ViewModel.
    /// Tüm personeli listeler; yeni personel ekleme ve silme işlemlerini yönetir.
    /// </summary>
    public class AdminDashboardViewModel : BaseViewModel
    {
        // ─── ALANLAR ─────────────────────────────────────────────────────────────
        private ObservableCollection<Employee> _employees = [];
        private Employee? _selectedEmployee;
        private string _searchText = string.Empty;
        private string _statusMessage = string.Empty;

        // Yeni personel ekleme formu alanıları (hızlı form - Personel sayfasındaki)
        private string _newFirstName = string.Empty;
        private string _newLastName = string.Empty;
        private string _newEmail = string.Empty;
        private string _newPhone = string.Empty;
        private decimal _newSalary;
        private int? _newDepartmentId;
        private int? _newPositionId;

        // Tam personel ekleme formu alanıları (ayrı sayfa)
        private string _fullAddress = string.Empty;
        private DateTime _fullDob = new DateTime(1990, 1, 1);
        private DateTime _fullHireDate = DateTime.Today;
        private int? _fullShiftId;
        private int? _fullSupervisorId;
        private string _fullAddFormStatus = string.Empty;

        // Dashboard istatistikleri
        private int _totalEmployees;
        private int _totalDepartments;
        private decimal _avgSalary;
        private string _currentUserName = string.Empty;

        // ─── ÖZELLİKLER ──────────────────────────────────────────────────────────

        /// <summary>DataGrid'e bağlı personel listesi.</summary>
        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set => SetProperty(ref _employees, value);
        }

        /// <summary>DataGrid'de seçili personel.</summary>
        public Employee? SelectedEmployee
        {
            get => _selectedEmployee;
            set => SetProperty(ref _selectedEmployee, value);
        }

        /// <summary>Arama kutusu metni; değişince filtrelemeyi tetikler.</summary>
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    FilterEmployees();
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private string _currentView = "Personel";
        /// <summary>Şu an gösterilen aktif görünüm/sayfa.</summary>
        public string CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        // ── Yeni Personel Formu Özellikleri ─────────────────────────────────────
        public string NewFirstName   { get => _newFirstName;   set => SetProperty(ref _newFirstName, value); }
        public string NewLastName    { get => _newLastName;    set => SetProperty(ref _newLastName, value); }
        public string NewEmail       { get => _newEmail;       set => SetProperty(ref _newEmail, value); }
        public string NewPhone       { get => _newPhone;       set => SetProperty(ref _newPhone, value); }
        public decimal NewSalary     { get => _newSalary;      set => SetProperty(ref _newSalary, value); }
        public int? NewDepartmentId  { get => _newDepartmentId; set => SetProperty(ref _newDepartmentId, value); }
        public int? NewPositionId    { get => _newPositionId;   set => SetProperty(ref _newPositionId, value); }

        // ── Tam Personel Ekleme Formu Özellikleri ───────────────────────────────
        public string FullAddress      { get => _fullAddress;     set => SetProperty(ref _fullAddress, value); }
        public DateTime FullDob        { get => _fullDob;         set => SetProperty(ref _fullDob, value); }
        public DateTime FullHireDate   { get => _fullHireDate;    set => SetProperty(ref _fullHireDate, value); }
        public int? FullShiftId        { get => _fullShiftId;     set => SetProperty(ref _fullShiftId, value); }
        public int? FullSupervisorId   { get => _fullSupervisorId; set => SetProperty(ref _fullSupervisorId, value); }
        public string FullAddFormStatus { get => _fullAddFormStatus; set => SetProperty(ref _fullAddFormStatus, value); }

        // ── Dashboard İstatistikleri ─────────────────────────────────────────────
        public int TotalEmployees    { get => _totalEmployees;  set => SetProperty(ref _totalEmployees, value); }
        public int TotalDepartments  { get => _totalDepartments; set => SetProperty(ref _totalDepartments, value); }
        public decimal AvgSalary     { get => _avgSalary;       set => SetProperty(ref _avgSalary, value); }
        public string CurrentUserName { get => _currentUserName; set => SetProperty(ref _currentUserName, value); }

        // ── Yeni Departman Formu Özellikleri ──────────────────────────────────────
        private string _newDepartmentName = string.Empty;
        public string NewDepartmentName { get => _newDepartmentName; set => SetProperty(ref _newDepartmentName, value); }

        private string _newDepartmentLocation = string.Empty;
        public string NewDepartmentLocation { get => _newDepartmentLocation; set => SetProperty(ref _newDepartmentLocation, value); }

        private Department? _selectedDepartment;
        public Department? SelectedDepartment
        {
            get => _selectedDepartment;
            set => SetProperty(ref _selectedDepartment, value);
        }

        /// <summary>ComboBox için departman listesi.</summary>
        public ObservableCollection<Department> Departments { get; } = [];

        /// <summary>ComboBox için pozisyon listesi.</summary>
        public ObservableCollection<Position> Positions { get; } = [];

        /// <summary>Tam form için vardiya listesi.</summary>
        public ObservableCollection<Shift> Shifts { get; } = [];

        // ── Bordro ───────────────────────────────────────────────────────────
        public ObservableCollection<Payroll> Payrolls { get; } = [];
        private Payroll? _selectedPayroll;
        public Payroll? SelectedPayroll { get => _selectedPayroll; set => SetProperty(ref _selectedPayroll, value); }

        private decimal _totalPayroll;
        public decimal TotalPayroll { get => _totalPayroll; set => SetProperty(ref _totalPayroll, value); }
        private decimal _totalBonus;
        public decimal TotalBonus { get => _totalBonus; set => SetProperty(ref _totalBonus, value); }

        // ── İzin Yönetimi ────────────────────────────────────────────────
        public ObservableCollection<Leave> Leaves { get; } = [];
        private Leave? _selectedLeave;
        public Leave? SelectedLeave { get => _selectedLeave; set => SetProperty(ref _selectedLeave, value); }

        private int _pendingLeaves;
        public int PendingLeaves { get => _pendingLeaves; set => SetProperty(ref _pendingLeaves, value); }
        private int _approvedLeaves;
        public int ApprovedLeaves { get => _approvedLeaves; set => SetProperty(ref _approvedLeaves, value); }

        // ── Raporlar ─────────────────────────────────────────────────────────
        public ObservableCollection<Employee> TopEarners { get; } = [];
        public ObservableCollection<DeptSalaryStat> DeptSalaryStats { get; } = [];

        // ─── KOMUTLAR ─────────────────────────────────────────────────────────────

        public ICommand LoadEmployeesCommand    { get; }
        public ICommand AddEmployeeCommand      { get; }
        public ICommand AddEmployeeFullCommand  { get; }  // Tam form
        public ICommand DeleteEmployeeCommand   { get; }
        public ICommand AddDepartmentCommand    { get; }
        public ICommand DeleteDepartmentCommand { get; }
        public ICommand RefreshCommand          { get; }
        public ICommand LogoutCommand           { get; }
        public ICommand SwitchViewCommand       { get; }
        public ICommand ApproveLeaveCommand     { get; }
        public ICommand RejectLeaveCommand      { get; }

        // ─── OLAYLAR ──────────────────────────────────────────────────────────────

        /// <summary>Çıkış yapıldığında tetiklenir.</summary>
        public event Action? LogoutRequested;

        // ─── CONSTRUCTOR ──────────────────────────────────────────────────────────

        public AdminDashboardViewModel(SystemUser currentUser)
        {
            CurrentUserName = currentUser.Username;

            LoadEmployeesCommand    = new RelayCommand(_ => LoadEmployees());
            AddEmployeeCommand      = new RelayCommand(_ => AddEmployee(), _ => CanAddEmployee());
            AddEmployeeFullCommand  = new RelayCommand(_ => AddEmployeeFull(), _ => CanAddEmployee());
            DeleteEmployeeCommand   = new RelayCommand(_ => DeleteEmployee(), _ => SelectedEmployee != null);
            AddDepartmentCommand    = new RelayCommand(_ => AddDepartment(), _ => !string.IsNullOrWhiteSpace(NewDepartmentName));
            DeleteDepartmentCommand = new RelayCommand(_ => DeleteDepartment(), _ => SelectedDepartment != null);
            ApproveLeaveCommand     = new RelayCommand(_ => UpdateLeaveStatus("Onaylandı"), _ => SelectedLeave?.Status == "Beklemede");
            RejectLeaveCommand      = new RelayCommand(_ => UpdateLeaveStatus("Reddedildi"),  _ => SelectedLeave?.Status == "Beklemede");
            RefreshCommand          = new RelayCommand(_ => { LoadEmployees(); LoadDepartments(); LoadPayrolls(); LoadLeaves(); LoadStats(); StatusMessage = "Veriler yenilendi."; });
            LogoutCommand           = new RelayCommand(_ => LogoutRequested?.Invoke());
            SwitchViewCommand       = new RelayCommand(p => { CurrentView = p?.ToString() ?? "Personel"; OnViewSwitched(); });

            // İlk yüklemeler
            LoadDepartments();
            LoadPositions();
            LoadShifts();
            LoadEmployees();
            LoadPayrolls();
            LoadLeaves();
            LoadStats();
            LoadReports();
        }

        // ─── VERİ YÜKLEME METODLARı ──────────────────────────────────────────────

        /// <summary>
        /// Tüm personeli JOIN ile departman ve pozisyon adlarıyla birlikte çeker.
        /// </summary>
        private void LoadEmployees()
        {
            try
            {
                const string sql = @"
                    SELECT
                        e.emp_id, e.first_name, e.last_name, e.phone,
                        e.address, e.dob, e.hire_date, e.salary, e.email,
                        e.department_id, d.name AS department_name,
                        e.position_id,  p.title AS position_title,
                        e.shift_id,     s.shift_name,
                        e.supervisor_id
                    FROM dbo.EMPLOYEE e
                    LEFT JOIN dbo.DEPARTMENT d ON e.department_id = d.department_id
                    LEFT JOIN dbo.POSITION   p ON e.position_id   = p.position_id
                    LEFT JOIN dbo.SHIFT      s ON e.shift_id       = s.shift_id
                    ORDER BY e.emp_id";

                var table = DatabaseHelper.ExecuteQuery(sql);
                Employees.Clear();

                foreach (System.Data.DataRow row in table.Rows)
                {
                    Employees.Add(new Employee
                    {
                        EmpId          = Convert.ToInt32(row["emp_id"]),
                        FirstName      = row["first_name"].ToString()!,
                        LastName       = row["last_name"].ToString()!,
                        Phone          = row["phone"]    == DBNull.Value ? null : row["phone"].ToString(),
                        Address        = row["address"]  == DBNull.Value ? null : row["address"].ToString(),
                        Dob            = row["dob"]      == DBNull.Value ? null : Convert.ToDateTime(row["dob"]),
                        HireDate       = row["hire_date"]== DBNull.Value ? null : Convert.ToDateTime(row["hire_date"]),
                        Salary         = row["salary"]   == DBNull.Value ? null : Convert.ToDecimal(row["salary"]),
                        Email          = row["email"]    == DBNull.Value ? null : row["email"].ToString(),
                        DepartmentId   = row["department_id"] == DBNull.Value ? null : Convert.ToInt32(row["department_id"]),
                        DepartmentName = row["department_name"] == DBNull.Value ? null : row["department_name"].ToString(),
                        PositionId     = row["position_id"] == DBNull.Value ? null : Convert.ToInt32(row["position_id"]),
                        PositionTitle  = row["position_title"] == DBNull.Value ? null : row["position_title"].ToString(),
                        ShiftName      = row["shift_name"] == DBNull.Value ? null : row["shift_name"].ToString(),
                        SupervisorId   = row["supervisor_id"] == DBNull.Value ? null : Convert.ToInt32(row["supervisor_id"])
                    });
                }

                StatusMessage = $"Toplam {Employees.Count} personel yüklendi.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Hata: {ex.Message}";
            }
        }

        /// <summary>Departmanları ComboBox ve DataGrid için yükler.</summary>
        private void LoadDepartments()
        {
            try
            {
                var table = DatabaseHelper.ExecuteQuery("SELECT department_id, name, location, manager_id FROM dbo.DEPARTMENT ORDER BY name");
                Departments.Clear();
                foreach (System.Data.DataRow row in table.Rows)
                    Departments.Add(new Department
                    {
                        DepartmentId = Convert.ToInt32(row["department_id"]),
                        Name = row["name"].ToString()!,
                        Location = row["location"] == DBNull.Value ? null : row["location"].ToString(),
                        ManagerId = row["manager_id"] == DBNull.Value ? null : Convert.ToInt32(row["manager_id"])
                    });
            }
            catch { /* Sessizce geç; kullanıcı arayüzü çökmez */ }
        }

        /// <summary>Pozisyonları ComboBox için yükler.</summary>
        private void LoadPositions()
        {
            try
            {
                var table = DatabaseHelper.ExecuteQuery("SELECT position_id, title FROM dbo.POSITION ORDER BY title");
                Positions.Clear();
                foreach (System.Data.DataRow row in table.Rows)
                    Positions.Add(new Position
                    {
                        PositionId = Convert.ToInt32(row["position_id"]),
                        Title = row["title"].ToString()!
                    });
            }
            catch { }
        }

        /// <summary>Dashboard istatistiklerini hesaplar.</summary>
        private void LoadStats()
        {
            try
            {
                var result = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.EMPLOYEE");
                TotalEmployees = result == null ? 0 : Convert.ToInt32(result);

                result = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.DEPARTMENT");
                TotalDepartments = result == null ? 0 : Convert.ToInt32(result);

                result = DatabaseHelper.ExecuteScalar("SELECT AVG(salary) FROM dbo.EMPLOYEE WHERE salary IS NOT NULL");
                AvgSalary = result == null || result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
            catch { }
        }

        // ─── EKLEME / SİLME ───────────────────────────────────────────────────────

        /// <summary>Yeni personel ekler (sp_YeniPersonelEkle stored procedure'ünü çağırır).</summary>
        private void AddEmployee()
        {
            try
            {
                // Kimlik (Identity) tohumu bozulmalarını otomatik düzelt (Örn: Manuel silme/ekleme sonrası Duplicate Key hatası)
                try
                {
                    DatabaseHelper.ExecuteNonQuery("DBCC CHECKIDENT ('dbo.EMPLOYEE')");
                }
                catch { /* Sessizce geç, yetki yoksa veya identity değilse devam et */ }

                // Stored Procedure yeterince basit; ek alanlar için direkt INSERT kullanılıyor.
                const string sql = @"
                    INSERT INTO dbo.EMPLOYEE
                        (first_name, last_name, email, phone, salary, department_id, position_id, hire_date)
                    VALUES
                        (@Ad, @Soyad, @Email, @Telefon, @Maas, @DeptID, @PosID, GETDATE())";

                var parameters = new[]
                {
                    new SqlParameter("@Ad",      NewFirstName.Trim()),
                    new SqlParameter("@Soyad",   NewLastName.Trim()),
                    new SqlParameter("@Email",   string.IsNullOrWhiteSpace(NewEmail) ? DBNull.Value : (object)NewEmail.Trim()),
                    new SqlParameter("@Telefon", string.IsNullOrWhiteSpace(NewPhone) ? DBNull.Value : (object)NewPhone.Trim()),
                    new SqlParameter("@Maas",    NewSalary),
                    new SqlParameter("@DeptID",  NewDepartmentId.HasValue ? (object)NewDepartmentId.Value : DBNull.Value),
                    new SqlParameter("@PosID",   NewPositionId.HasValue   ? (object)NewPositionId.Value   : DBNull.Value)
                };

                DatabaseHelper.ExecuteNonQuery(sql, parameters);

                // Formu sıfırla
                NewFirstName = NewLastName = NewEmail = NewPhone = string.Empty;
                NewSalary = 0;
                NewDepartmentId = null;
                NewPositionId = null;

                // Listeyi yenile
                LoadEmployees();
                LoadStats();
                StatusMessage = "✓ Personel başarıyla eklendi.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ekleme hatası: {ex.Message}";
            }
        }

        /// <summary>Seçili personeli siler. Onay kutusu gösterir.</summary>
        private void DeleteEmployee()
        {
            if (SelectedEmployee == null) return;

            var confirm = MessageBox.Show(
                $"'{SelectedEmployee.FullName}' adlı personeli silmek istediğinizden emin misiniz?",
                "Personel Silme Onayı",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                // Mevcut SQL Server'da (sql den gelen kişiler) diğer tablolara (Maaş, İzin, Yoklama vb.)
                // kayıtlı olan personellerin silinebilmesi için "Cascade Delete" işlemi uygulanır.
                const string sql = @"
BEGIN TRY
    BEGIN TRAN;
    
    IF OBJECT_ID('dbo.[ATTENDANCE]', 'U') IS NOT NULL DELETE FROM dbo.[ATTENDANCE] WHERE emp_id = @EmpId;
    IF OBJECT_ID('dbo.[LEAVE]', 'U') IS NOT NULL DELETE FROM dbo.[LEAVE] WHERE emp_id = @EmpId;
    IF OBJECT_ID('dbo.[PAYROLL]', 'U') IS NOT NULL DELETE FROM dbo.[PAYROLL] WHERE emp_id = @EmpId;
    IF OBJECT_ID('dbo.[SALARY_HISTORY]', 'U') IS NOT NULL DELETE FROM dbo.[SALARY_HISTORY] WHERE emp_id = @EmpId;
    IF OBJECT_ID('dbo.[SYSTEM_USER]', 'U') IS NOT NULL DELETE FROM dbo.[SYSTEM_USER] WHERE emp_id = @EmpId;
    
    IF OBJECT_ID('dbo.[DEPARTMENT]', 'U') IS NOT NULL 
        UPDATE dbo.[DEPARTMENT] SET manager_id = NULL WHERE manager_id = @EmpId;
        
    IF OBJECT_ID('dbo.[EMPLOYEE]', 'U') IS NOT NULL 
        UPDATE dbo.[EMPLOYEE] SET supervisor_id = NULL WHERE supervisor_id = @EmpId;
        
    DELETE FROM dbo.[EMPLOYEE] WHERE emp_id = @EmpId;
    
    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    THROW;
END CATCH";

                var parameters = new[] { new SqlParameter("@EmpId", SelectedEmployee.EmpId) };
                DatabaseHelper.ExecuteNonQuery(sql, parameters);

                LoadEmployees();
                LoadStats();
                StatusMessage = "✓ Personel silindi.";
            }
            catch (Exception ex)
            {
                // Foreign Key ihlali gibi SQL hataları için kullanıcı dostu mesaj
                StatusMessage = $"Silme hatası: {ex.Message}";
            }
        }

        // ─── DEPARTMAN EKLEME / SİLME ─────────────────────────────────────────────

        private void AddDepartment()
        {
            try
            {
                const string sql = "INSERT INTO dbo.[DEPARTMENT] (name, location) VALUES (@Name, @Location)";
                var parameters = new[]
                {
                    new SqlParameter("@Name", NewDepartmentName.Trim()),
                    new SqlParameter("@Location", string.IsNullOrWhiteSpace(NewDepartmentLocation) ? DBNull.Value : (object)NewDepartmentLocation.Trim())
                };
                DatabaseHelper.ExecuteNonQuery(sql, parameters);
                
                NewDepartmentName = string.Empty;
                NewDepartmentLocation = string.Empty;
                
                LoadDepartments();
                LoadStats();
                StatusMessage = "✓ Departman başarıyla eklendi.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ekleme hatası: {ex.Message}";
            }
        }

        private void DeleteDepartment()
        {
            if (SelectedDepartment == null) return;

            var confirm = MessageBox.Show(
                $"'{SelectedDepartment.Name}' adlı departmanı silmek istediğinizden emin misiniz? (Bu departmandaki personellerin departman bilgisi temizlenecektir)",
                "Departman Silme Onayı",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                const string sql = @"
BEGIN TRY
    BEGIN TRAN;
    IF OBJECT_ID('dbo.[EMPLOYEE]', 'U') IS NOT NULL
        UPDATE dbo.[EMPLOYEE] SET department_id = NULL WHERE department_id = @DeptId;
        
    DELETE FROM dbo.[DEPARTMENT] WHERE department_id = @DeptId;
    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    THROW;
END CATCH";
                var parameters = new[] { new SqlParameter("@DeptId", SelectedDepartment.DepartmentId) };
                DatabaseHelper.ExecuteNonQuery(sql, parameters);

                LoadDepartments();
                LoadEmployees(); // Çalışanların departmanı güncellenmiş olabilir
                LoadStats();
                StatusMessage = "✓ Departman silindi.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Silme hatası: {ex.Message}";
            }
        }

        // ─── FİLTRELEME ──────────────────────────────────────────────────────────

        private void FilterEmployees()
        {
            if (string.IsNullOrWhiteSpace(SearchText)) { LoadEmployees(); return; }
            var lower = SearchText.ToLowerInvariant();
            var filtered = Employees
                .Where(e =>
                    e.FullName.Contains(lower, StringComparison.CurrentCultureIgnoreCase) ||
                    (e.DepartmentName?.Contains(lower, StringComparison.CurrentCultureIgnoreCase) == true) ||
                    (e.PositionTitle?.Contains(lower, StringComparison.CurrentCultureIgnoreCase) == true) ||
                    (e.Email?.Contains(lower, StringComparison.CurrentCultureIgnoreCase) == true))
                .ToList();
            Employees = new ObservableCollection<Employee>(filtered);
        }

        // ─── BORDRO ────────────────────────────────────────────────────────────────

        private void LoadPayrolls()
        {
            try
            {
                const string sql = @"
                    SELECT p.payroll_id, p.emp_id,
                           e.first_name + ' ' + e.last_name AS employee_name,
                           d.name AS department_name,
                           p.pay_month, p.worked_days, p.net_paid, p.bonus
                    FROM dbo.[PAYROLL] p
                    LEFT JOIN dbo.[EMPLOYEE] e ON p.emp_id = e.emp_id
                    LEFT JOIN dbo.[DEPARTMENT] d ON e.department_id = d.department_id
                    ORDER BY p.payroll_id DESC";
                var table = DatabaseHelper.ExecuteQuery(sql);
                Payrolls.Clear();
                decimal totalNet = 0, totalBonus = 0;
                foreach (System.Data.DataRow row in table.Rows)
                {
                    var pr = new Payroll
                    {
                        PayrollId    = Convert.ToInt32(row["payroll_id"]),
                        EmpId        = row["emp_id"] == DBNull.Value ? null : Convert.ToInt32(row["emp_id"]),
                        EmployeeName = row["employee_name"]?.ToString() ?? "Bilinmiyor",
                        DepartmentName = row["department_name"] == DBNull.Value ? null : row["department_name"].ToString(),
                        PayMonth     = row["pay_month"]?.ToString(),
                        WorkedDays   = row["worked_days"] == DBNull.Value ? null : Convert.ToInt32(row["worked_days"]),
                        NetPaid      = row["net_paid"] == DBNull.Value ? null : Convert.ToDecimal(row["net_paid"]),
                        Bonus        = row["bonus"] == DBNull.Value ? null : Convert.ToDecimal(row["bonus"])
                    };
                    totalNet += pr.NetPaid ?? 0;
                    totalBonus += pr.Bonus ?? 0;
                    Payrolls.Add(pr);
                }
                TotalPayroll = totalNet;
                TotalBonus = totalBonus;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Bordro yükleme hatası: {ex.Message}";
            }
        }

        // ─── İZİN YÖNETİMİ ───────────────────────────────────────────────────────

        private void LoadLeaves()
        {
            try
            {
                const string sql = @"
                    SELECT l.leave_id, l.emp_id,
                           e.first_name + ' ' + e.last_name AS employee_name,
                           d.name AS department_name,
                           l.type, l.start_date, l.end_date, l.status
                    FROM dbo.[LEAVE] l
                    LEFT JOIN dbo.[EMPLOYEE] e ON l.emp_id = e.emp_id
                    LEFT JOIN dbo.[DEPARTMENT] d ON e.department_id = d.department_id
                    ORDER BY l.start_date DESC";
                var table = DatabaseHelper.ExecuteQuery(sql);
                Leaves.Clear();
                int pending = 0, approved = 0;
                foreach (System.Data.DataRow row in table.Rows)
                {
                    var lv = new Leave
                    {
                        LeaveId      = Convert.ToInt32(row["leave_id"]),
                        EmpId        = row["emp_id"] == DBNull.Value ? null : Convert.ToInt32(row["emp_id"]),
                        EmployeeName = row["employee_name"]?.ToString() ?? "Bilinmiyor",
                        DepartmentName = row["department_name"] == DBNull.Value ? null : row["department_name"].ToString(),
                        LeaveType    = row["type"] == DBNull.Value ? null : row["type"].ToString(),
                        StartDate    = row["start_date"] == DBNull.Value ? null : Convert.ToDateTime(row["start_date"]),
                        EndDate      = row["end_date"] == DBNull.Value ? null : Convert.ToDateTime(row["end_date"]),
                        Status       = row["status"] == DBNull.Value ? "Beklemede" : row["status"].ToString()
                    };
                    if (lv.Status == "Beklemede") pending++;
                    else if (lv.Status == "Onaylandı") approved++;
                    Leaves.Add(lv);
                }
                PendingLeaves = pending;
                ApprovedLeaves = approved;
            }
            catch (Exception ex)
            {
                StatusMessage = $"İzin yükleme hatası: {ex.Message}";
            }
        }

        private void UpdateLeaveStatus(string newStatus)
        {
            if (SelectedLeave == null) return;
            try
            {
                const string sql = "UPDATE dbo.[LEAVE] SET status = @Status WHERE leave_id = @LeaveId";
                DatabaseHelper.ExecuteNonQuery(sql, [
                    new SqlParameter("@Status", newStatus),
                    new SqlParameter("@LeaveId", SelectedLeave.LeaveId)
                ]);
                LoadLeaves();
                StatusMessage = newStatus == "Onaylandı" ? "✓ İzin onaylandı." : "✓ İzin reddedildi.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Hata: {ex.Message}";
            }
        }

        // ─── SAYFA GEÇİŞİ YAN ETKİLERİ ──────────────────────────────────────────

        private void OnViewSwitched()
        {
            // Sayfaya geçilince ilgili veriyi tazele
            switch (CurrentView)
            {
                case "Bordro":         LoadPayrolls(); break;
                case "İzin Yönetimi": LoadLeaves(); break;
                case "Departmanlar":  LoadDepartments(); break;
                case "Raporlar":      LoadReports(); break;
            }
        }

        // ─── YARDIMCI METODlar ────────────────────────────────────────────────────

        private bool CanAddEmployee()
            => !string.IsNullOrWhiteSpace(NewFirstName) && !string.IsNullOrWhiteSpace(NewLastName);

        private void LoadReports()
        {
            try
            {
                // En yüksek maaşlı 5 çalışan
                const string topSql = @"
                    SELECT TOP 5 e.emp_id, e.first_name, e.last_name, e.salary,
                           d.name AS department_name, p.title AS position_title
                    FROM dbo.EMPLOYEE e
                    LEFT JOIN dbo.DEPARTMENT d ON e.department_id = d.department_id
                    LEFT JOIN dbo.POSITION p   ON e.position_id   = p.position_id
                    ORDER BY e.salary DESC";
                TopEarners.Clear();
                var topTable = DatabaseHelper.ExecuteQuery(topSql);
                foreach (System.Data.DataRow row in topTable.Rows)
                    TopEarners.Add(new Employee
                    {
                        EmpId          = Convert.ToInt32(row["emp_id"]),
                        FirstName      = row["first_name"].ToString()!,
                        LastName       = row["last_name"].ToString()!,
                        Salary         = row["salary"] == DBNull.Value ? null : Convert.ToDecimal(row["salary"]),
                        DepartmentName = row["department_name"] == DBNull.Value ? null : row["department_name"].ToString(),
                        PositionTitle  = row["position_title"]  == DBNull.Value ? null : row["position_title"].ToString()
                    });

                // Departman bazlı maaş istatistikleri
                const string deptSql = @"
                    SELECT d.name AS department_name,
                           COUNT(e.emp_id) AS employee_count,
                           ISNULL(SUM(e.salary), 0) AS total_salary,
                           ISNULL(AVG(e.salary), 0) AS avg_salary
                    FROM dbo.DEPARTMENT d
                    LEFT JOIN dbo.EMPLOYEE e ON e.department_id = d.department_id
                    GROUP BY d.name
                    ORDER BY avg_salary DESC";
                DeptSalaryStats.Clear();
                var deptTable = DatabaseHelper.ExecuteQuery(deptSql);
                foreach (System.Data.DataRow row in deptTable.Rows)
                    DeptSalaryStats.Add(new DeptSalaryStat
                    {
                        DepartmentName = row["department_name"].ToString()!,
                        EmployeeCount  = Convert.ToInt32(row["employee_count"]),
                        TotalSalary    = Convert.ToDecimal(row["total_salary"]),
                        AvgSalary      = Convert.ToDecimal(row["avg_salary"])
                    });
            }
            catch (Exception ex)
            {
                StatusMessage = $"Rapor yükleme hatası: {ex.Message}";
            }
        }
        private void LoadShifts()
        {
            try
            {
                var table = DatabaseHelper.ExecuteQuery("SELECT shift_id, shift_name, start_time, end_time FROM dbo.SHIFT ORDER BY shift_name");
                Shifts.Clear();
                foreach (System.Data.DataRow row in table.Rows)
                    Shifts.Add(new Shift
                    {
                        ShiftId   = Convert.ToInt32(row["shift_id"]),
                        ShiftName = row["shift_name"].ToString()!
                    });
            }
            catch { }
        }

        private void AddEmployeeFull()
        {
            if (string.IsNullOrWhiteSpace(NewFirstName) || string.IsNullOrWhiteSpace(NewLastName))
            {
                FullAddFormStatus = "❌ Ad ve soyad zorunludur.";
                return;
            }
            try
            {
                const string sql = @"
                    INSERT INTO dbo.[EMPLOYEE]
                        (first_name, last_name, email, phone, address, dob, hire_date,
                         salary, department_id, position_id, shift_id, supervisor_id)
                    VALUES
                        (@FirstName, @LastName, @Email, @Phone, @Address, @Dob, @HireDate,
                         @Salary, @DeptId, @PosId, @ShiftId, @SuperId)";

                var p = new[]
                {
                    new SqlParameter("@FirstName", NewFirstName.Trim()),
                    new SqlParameter("@LastName",  NewLastName.Trim()),
                    new SqlParameter("@Email",     string.IsNullOrWhiteSpace(NewEmail)   ? DBNull.Value : (object)NewEmail.Trim()),
                    new SqlParameter("@Phone",     string.IsNullOrWhiteSpace(NewPhone)   ? DBNull.Value : (object)NewPhone.Trim()),
                    new SqlParameter("@Address",   string.IsNullOrWhiteSpace(FullAddress) ? DBNull.Value : (object)FullAddress.Trim()),
                    new SqlParameter("@Dob",       FullDob == default ? DBNull.Value : (object)FullDob),
                    new SqlParameter("@HireDate",  FullHireDate == default ? (object)DateTime.Today : FullHireDate),
                    new SqlParameter("@Salary",    NewSalary == 0 ? DBNull.Value : (object)NewSalary),
                    new SqlParameter("@DeptId",    NewDepartmentId.HasValue  ? (object)NewDepartmentId.Value  : DBNull.Value),
                    new SqlParameter("@PosId",     NewPositionId.HasValue    ? (object)NewPositionId.Value    : DBNull.Value),
                    new SqlParameter("@ShiftId",   FullShiftId.HasValue      ? (object)FullShiftId.Value      : DBNull.Value),
                    new SqlParameter("@SuperId",   FullSupervisorId.HasValue ? (object)FullSupervisorId.Value : DBNull.Value)
                };
                DatabaseHelper.ExecuteNonQuery(sql, p);

                // Formu temizle
                NewFirstName = NewLastName = NewEmail = NewPhone = string.Empty;
                FullAddress = string.Empty;
                NewSalary = 0;
                NewDepartmentId = NewPositionId = FullShiftId = FullSupervisorId = null;
                FullDob = new DateTime(1990, 1, 1);
                FullHireDate = DateTime.Today;

                FullAddFormStatus = "✅ Personel başarıyla eklendi!";
                LoadEmployees();
                LoadStats();
                LoadReports();
            }
            catch (Exception ex)
            {
                FullAddFormStatus = $"❌ Hata: {ex.Message}";
            }
        }
    }
}
