using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// DBHelper - Central helper class for database connection and shared utilities.
/// </summary>
public class DBHelper
{
    // Read connection string from Web.config
    private static string connStr =
        ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;

    /// <summary>
    /// Returns a SqlConnection.
    /// </summary>
    public static SqlConnection GetConnection()
    {
        SqlConnection con = new SqlConnection(connStr);
        return con;
    }

    /// <summary>
    /// Hashes a plain-text password using SHA-256.
    /// </summary>
    public static string HashPassword(string plainText)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));

            StringBuilder sb = new StringBuilder();

            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }
    }

    /// <summary>
    /// Validates password strength.
    /// </summary>
    public static string ValidatePassword(string password)
    {
        if (password.Length < 8)
            return "Password must be at least 8 characters long.";

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;
        bool hasSpecial = false;

        string special = "!@#$%^&*()_+-=[]{}|;':\",./<>?";

        foreach (char c in password)
        {
            if (char.IsUpper(c))
                hasUpper = true;

            if (char.IsLower(c))
                hasLower = true;

            if (char.IsDigit(c))
                hasDigit = true;

            if (special.Contains(c.ToString()))
                hasSpecial = true;
        }

        if (!hasUpper)
            return "Password must contain at least one uppercase letter.";

        if (!hasLower)
            return "Password must contain at least one lowercase letter.";

        if (!hasDigit)
            return "Password must contain at least one number.";

        if (!hasSpecial)
            return "Password must contain at least one special character.";

        return "";
    }
}