# EMP HRMS – Personel Yönetim Sistemi
### C# WPF · MVVM · SQL Server · Glassmorphism UI

---

## 🚀 Projeyi Açma

1. **Visual Studio 2022** (veya 2019) ile `EMP_HRMS.csproj` dosyasını açın.
2. NuGet paketini yükleyin:  
   ```
   Tools → NuGet Package Manager → Manage NuGet Packages for Solution
   → Microsoft.Data.SqlClient 5.2.1
   ```
3. `Helpers/DatabaseHelper.cs` dosyasındaki bağlantı dizesini düzenleyin:
   ```csharp
   private static readonly string _connectionString =
       "Server=SUNUCU_ADINIZ;Database=Proje_Veritabani;Integrated Security=True;TrustServerCertificate=True;";
   ```
   > `SUNUCU_ADINIZ` yerine `localhost`, `.\SQLEXPRESS` veya gerçek sunucu adınızı yazın.
4. **F5** ile çalıştırın.

---

## 🔑 Test Hesapları

| Kullanıcı Adı | Şifre       | Rol   | Açılacak Ekran        |
|--------------|-------------|-------|----------------------|
| `omer_admin` | `omerkaragoz` | Admin | Admin Dashboard      |
| `demir_kaya` | `CEO_2026`  | Admin | Admin Dashboard      |
| `zeynep.aras`| `123456`    | Employee | Çalışan Portalı   |

---

## 📁 Proje Yapısı

```
EMP_HRMS/
├── Models/
│   └── Models.cs               → Employee, Department, Position, Shift, SystemUser
├── ViewModels/
│   ├── BaseViewModel.cs        → INotifyPropertyChanged temel sınıfı
│   ├── LoginViewModel.cs       → Giriş & rol bazlı yönlendirme
│   ├── AdminDashboardViewModel.cs → Personel CRUD, istatistikler
│   └── EmployeeDashboardViewModel.cs → Kendi profilini görüntüleme
├── Views/
│   ├── LoginView.xaml          → Giriş ekranı (glassmorphism)
│   ├── AdminDashboardView.xaml → Admin paneli (sidebar, datagrid, form)
│   └── EmployeeDashboardView.xaml → Çalışan portalı
├── Commands/
│   └── RelayCommand.cs         → ICommand implementasyonu
├── Helpers/
│   ├── DatabaseHelper.cs       → SQL bağlantı yönetimi
│   └── StringToVisibilityConverter.cs → XAML converter
├── Styles/
│   └── AppStyles.xaml          → Tüm renkler, buton/textbox stilleri
└── App.xaml                    → Uygulama başlangıcı
```

---

## 🎨 Tasarım Özellikleri

- **Dark Theme**: `#0F0F1A` → `#16213E` gradient arka plan
- **Accent**: `#6C63FF` (Mor-İndigo) + `#00D4AA` (Teal)
- **Glassmorphism**: Yarı saydam panel, ince beyaz kenarlık, mor gölge
- **Rounded Corners**: 8–20px CornerRadius her yerde
- **Font**: Segoe UI

---

## 🗄️ Veritabanı Tabloları

| Tablo | Kullanım |
|-------|---------|
| `dbo.EMPLOYEE` | Personel bilgileri |
| `dbo.DEPARTMENT` | Departmanlar |
| `dbo.POSITION` | Pozisyon / Maaş |
| `dbo.SHIFT` | Vardiya |
| `dbo.SYSTEM_USER` | Giriş, şifre, rol |
| `dbo.PAYROLL` | Bordro |
| `dbo.LEAVE` | İzin kayıtları |
| `dbo.ATTENDANCE` | Devamsızlık |
| `dbo.SALARY_HISTORY` | Maaş geçmişi |

---

## ⚙️ Roller

| Rol | Yönlendirme |
|-----|------------|
| `Admin` | AdminDashboardView (tam CRUD) |
| `İK` | AdminDashboardView (tam CRUD) |
| `Employee` | EmployeeDashboardView (sadece kendi bilgileri) |
