namespace EMP_HRMS.Models
{
    /// <summary>
    /// dbo.EMPLOYEE tablosuna karşılık gelen model sınıfı.
    /// </summary>
    public class Employee
    {
        public int EmpId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime? Dob { get; set; }
        public DateTime? HireDate { get; set; }
        public decimal? Salary { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? PositionId { get; set; }
        public string? PositionTitle { get; set; }
        public int? ShiftId { get; set; }
        public string? ShiftName { get; set; }
        public string? ShiftStartTime { get; set; }
        public string? ShiftEndTime { get; set; }
        public int? SupervisorId { get; set; }
        public string? Email { get; set; }
    }

    /// <summary>
    /// dbo.DEPARTMENT tablosuna karşılık gelen model sınıfı.
    /// </summary>
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }
        public int? ManagerId { get; set; }
    }

    /// <summary>
    /// dbo.POSITION tablosuna karşılık gelen model sınıfı.
    /// </summary>
    public class Position
    {
        public int PositionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal? BaseSalary { get; set; }
    }

    /// <summary>
    /// dbo.SHIFT tablosuna karşılık gelen model sınıfı.
    /// </summary>
    public class Shift
    {
        public int ShiftId { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
    }

    /// <summary>
    /// dbo.SYSTEM_USER tablosuna karşılık gelen model sınıfı.
    /// Şifre alanı salt okunur tutulur; ViewModel'de güvenli işlenir.
    /// </summary>
    public class SystemUser
    {
        public int UserId { get; set; }
        public int? EmpId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    /// <summary>
    /// dbo.PAYROLL tablosuna karşılık gelen model sınıfı.
    /// Gerçek kolonlar: payroll_id, emp_id, pay_month, worked_days, net_paid, bonus
    /// </summary>
    public class Payroll
    {
        public int PayrollId { get; set; }
        public int? EmpId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public string? PayMonth { get; set; }
        public int? WorkedDays { get; set; }
        public decimal? NetPaid { get; set; }
        public decimal? Bonus { get; set; }
        public string NetPaidStr => (NetPaid ?? 0).ToString("N0") + " ₺";
        public string BonusStr => (Bonus ?? 0).ToString("N0") + " ₺";
    }

    /// <summary>
    /// dbo.LEAVE tablosuna karşılık gelen model sınıfı.
    /// Gerçek kolonlar: leave_id, emp_id, type, start_date, end_date, status
    /// </summary>
    public class Leave
    {
        public int LeaveId { get; set; }
        public int? EmpId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public string? LeaveType { get; set; }       // DB kolonu: type
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }           // Türkçe: Beklemede / Onaylandı / Reddedildi
        public string StartDateStr => StartDate?.ToString("dd.MM.yyyy") ?? "-";
        public string EndDateStr => EndDate?.ToString("dd.MM.yyyy") ?? "-";
        public int DurationDays => (StartDate.HasValue && EndDate.HasValue)
            ? (int)(EndDate.Value - StartDate.Value).TotalDays + 1 : 0;
        public string StatusDisplay => Status switch
        {
            "Onaylandı" => "✅ Onaylandı",
            "Reddedildi" => "❌ Reddedildi",
            "Beklemede"  => "⏳ Beklemede",
            _ => Status ?? "-"
        };
    }

    /// <summary>
    /// Raporlar ekranı için departman bazlı maaş istatistikleri.
    /// </summary>
    public class DeptSalaryStat
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal AvgSalary { get; set; }
    }
}
