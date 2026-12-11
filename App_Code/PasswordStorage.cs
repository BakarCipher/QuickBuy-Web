using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

public static class PasswordStorage
{
    private const string Format = "pbkdf2-sha256-v1";
    private const int Iterations = 600000;
    private const int SaltLength = 16;
    private const int KeyLength = 32;
    private const int HmacFlag = 8;

    public static string Hash(string password)
    {
        byte[] salt = new byte[SaltLength];
        using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            random.GetBytes(salt);

        return Format + "$" + Convert.ToBase64String(salt) + "$" +
            Convert.ToBase64String(DeriveKey(password, salt));
    }

    public static bool Verify(string password, string stored, out bool legacy)
    {
        legacy = false;
        string[] parts = stored.Split('$');
        if (parts.Length == 3 && parts[0] == Format)
        {
            byte[] salt;
            byte[] expected;
            try
            {
                salt = Convert.FromBase64String(parts[1]);
                expected = Convert.FromBase64String(parts[2]);
            }
            catch (FormatException)
            {
                return false;
            }
            return salt.Length == SaltLength && expected.Length == KeyLength &&
                FixedTimeEquals(expected, DeriveKey(password, salt));
        }

        if (stored.Length != KeyLength * 2)
            return false;

        string legacyHash = DBHelper.HashPassword(password);
        legacy = FixedTimeEquals(Encoding.UTF8.GetBytes(stored.ToLowerInvariant()),
            Encoding.UTF8.GetBytes(legacyHash));
        return legacy;
    }

    public static bool Upgrade(SqlConnection connection, bool admin, int id,
        string previous, string password)
    {
        string table = admin ? "Admins" : "Users";
        string idColumn = admin ? "admin_id" : "user_id";
        string condition = " WHERE " + idColumn + " = @id";
        string query = "UPDATE " + table + " SET password = @new" + condition +
            " AND CONVERT(varbinary(512), password) = CONVERT(varbinary(512), @old)";
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@new", SqlDbType.NVarChar, 256).Value = Hash(password);
            command.Parameters.Add("@old", SqlDbType.NVarChar, 256).Value = previous;
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            if (command.ExecuteNonQuery() == 1)
                return true;
        }

        // A concurrent login may have migrated this account first.
        using (SqlCommand command = new SqlCommand("SELECT password FROM " + table + condition, connection))
        {
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            string current = command.ExecuteScalar() as string;
            bool legacy;
            return current != null && Verify(password, current, out legacy) && !legacy;
        }
    }

    private static bool FixedTimeEquals(byte[] left, byte[] right)
    {
        if (left.Length != right.Length)
            return false;
        int difference = 0;
        for (int i = 0; i < left.Length; i++)
            difference |= left[i] ^ right[i];
        return difference == 0;
    }

    // Windows CNG supplies HMAC-SHA256 on the existing .NET Framework target.
    private static byte[] DeriveKey(string password, byte[] salt)
    {
        IntPtr algorithm;
        if (BCryptOpenAlgorithmProvider(out algorithm, "SHA256", null, HmacFlag) != 0)
            throw new CryptographicException("Cannot open the password hashing provider.");

        byte[] input = Encoding.UTF8.GetBytes(password);
        try
        {
            byte[] key = new byte[KeyLength];
            if (BCryptDeriveKeyPBKDF2(algorithm, input, input.Length, salt, salt.Length,
                Iterations, key, key.Length, 0) != 0)
                throw new CryptographicException("Password key derivation failed.");
            return key;
        }
        finally
        {
            Array.Clear(input, 0, input.Length);
            BCryptCloseAlgorithmProvider(algorithm, 0);
        }
    }

    [DllImport("bcrypt.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int BCryptOpenAlgorithmProvider(out IntPtr algorithm,
        string algorithmId, string implementation, int flags);

    [DllImport("bcrypt.dll", ExactSpelling = true)]
    private static extern int BCryptDeriveKeyPBKDF2(IntPtr algorithm, byte[] password,
        int passwordLength, byte[] salt, int saltLength, ulong iterations,
        [Out] byte[] key, int keyLength, int flags);

    [DllImport("bcrypt.dll", ExactSpelling = true)]
    private static extern int BCryptCloseAlgorithmProvider(IntPtr algorithm, int flags);
}
