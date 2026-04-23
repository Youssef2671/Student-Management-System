using Microsoft.Data.SqlClient;

public static class DatabaseHelper
{
    // ده العنوان اللي شفناه في الصورة بتاعتك
    // لاحظ كلمة university سمول زي ما إنت كاتبها في الـ SQL
    private static string connString = @"Server=localhost\SQLEXPRESS; Database=university; Integrated Security=True; TrustServerCertificate=True;";
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connString);
    }
}