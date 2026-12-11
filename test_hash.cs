using System;

internal static class PasswordHashSmokeTest
{
    private static void Main()
    {
        string password = Guid.NewGuid().ToString("N");
        string first = PasswordStorage.Hash(password);
        string second = PasswordStorage.Hash(password);
        bool legacy;

        if (first == second ||
            !PasswordStorage.Verify(password, first, out legacy) || legacy ||
            !PasswordStorage.Verify(password, second, out legacy) || legacy ||
            PasswordStorage.Verify(Guid.NewGuid().ToString("N"), first, out legacy))
            throw new InvalidOperationException("Password storage smoke test failed.");

        Console.WriteLine("Password storage smoke test passed.");
    }
}
