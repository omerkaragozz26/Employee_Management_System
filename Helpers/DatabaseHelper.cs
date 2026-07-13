using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace EMP_HRMS.Helpers
{
    /// <summary>
    /// Veritabanı bağlantısını merkezi olarak yöneten yardımcı sınıf.
    /// Tüm SQL işlemleri bu sınıf üzerinden gerçekleştirilir.
    /// </summary>
    public static class DatabaseHelper
    {
        // ─── BAĞLANTI DİZESİ ─────────────────────────────────────────────────────
        // SQL Server'ınızın adını ve veritabanı adını burada güncelleyin.
        // Örnek: Server=BILGISAYAR_ADIN\SQLEXPRESS  veya  Server=localhost
        private static readonly string _connectionString =
            "Server=.\\SQLEXPRESS;Database=Proje_Veritabani;Integrated Security=True;TrustServerCertificate=True;";

        // ─── BAĞLANTI ────────────────────────────────────────────────────────────

        /// <summary>
        /// Yeni ve açık bir SqlConnection nesnesi döndürür.
        /// Her kullanımdan sonra using bloğu ile kapatılmalıdır.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(_connectionString);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Bağlantıyı test eder; başarılıysa true, hata varsa mesajı out parametresine yazar.
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var conn = GetConnection();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // ─── SORGU YARDIMCILARI ───────────────────────────────────────────────────

        /// <summary>
        /// Parametre alan bir SELECT sorgusunu çalıştırır ve DataTable döndürür.
        /// </summary>
        public static DataTable ExecuteQuery(string sql, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            using var adapter = new SqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        /// <summary>
        /// INSERT / UPDATE / DELETE gibi veri değiştirici sorgular çalıştırır.
        /// Etkilenen satır sayısını döndürür.
        /// </summary>
        public static int ExecuteNonQuery(string sql, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Tek bir hücre değeri döndüren sorgular için kullanılır (COUNT, MAX vb.).
        /// </summary>
        public static object? ExecuteScalar(string sql, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteScalar();
        }

        /// <summary>
        /// Stored Procedure çalıştırmak için kullanılır.
        /// </summary>
        public static int ExecuteStoredProcedure(string procedureName, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(procedureName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }
    }
}
