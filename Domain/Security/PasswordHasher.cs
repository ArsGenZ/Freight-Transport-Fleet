using System;
using System.Security.Cryptography;

namespace FreightTransportFleet.Domain.Security;

/// <summary>
/// Хэширование и проверка паролей алгоритмом PBKDF2-SHA256.
/// Новые пароли хранятся с уникальной случайной солью; старые хэши,
/// созданные с фиксированной солью, по-прежнему проверяются для совместимости.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;
    private const char Separator = '|';

    /// <summary>
    /// Фиксированная соль старого формата хэширования. Используется только
    /// для проверки существующих пользователей и не применяется при новых записях.
    /// </summary>
    private static readonly byte[] LegacySalt =
    {
        0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88,
        0x99, 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF, 0x00
    };

    /// <summary>
    /// Вычисляет хэш пароля с уникальной солью и возвращает строку
    /// формата «Base64(соль)|Base64(хэш)».
    /// </summary>
    public static string Hash(string password)
    {
        if (password is null)
            throw new ArgumentNullException(nameof(password));

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        return $"{Convert.ToBase64String(salt)}{Separator}{Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// Проверяет пароль против сохранённого хэша. Поддерживает новый формат
    /// со солью и устаревший формат с фиксированной солью.
    /// </summary>
    public static bool Verify(string password, string storedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash))
            return false;

        string[] parts = storedHash.Split(Separator);
        if (parts.Length == 2 &&
            TryDecode(parts[0], out byte[] salt) &&
            TryDecode(parts[1], out byte[] expectedHash))
        {
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }

        // Совместимость со старыми записями, где хэш создавался без хранения соли.
        try
        {
            byte[] legacyExpected = Convert.FromBase64String(storedHash);
            byte[] legacyActual = Rfc2898DeriveBytes.Pbkdf2(
                password,
                LegacySalt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return CryptographicOperations.FixedTimeEquals(legacyActual, legacyExpected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static bool TryDecode(string value, out byte[] data)
    {
        try
        {
            data = Convert.FromBase64String(value);
            return true;
        }
        catch (FormatException)
        {
            data = Array.Empty<byte>();
            return false;
        }
    }
}