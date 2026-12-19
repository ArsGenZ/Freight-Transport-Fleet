using System.Security.Cryptography;
using FreightTransportFleet.Domain.Entities;

namespace FreightTransportFleet.Infrastructure.Data;

/// <summary>
/// Заполняет базу данных стартовыми (seed) данными, если таблицы пустые.
/// Работает с уже существующей БД TransportFleetDB (Database First).
/// </summary>
public static class DbInitializer
{
    /// Последовательно заполняет каждую таблицу, если она пуста
    public static void Initialize(AppDbContext context)
    {
        // Убеждаемся, что БД доступна (для существующей БД это не создаёт таблицы заново)
        context.Database.EnsureCreated();

        SeedUsers(context);
        SeedCustomers(context);
        SeedDrivers(context);
        SeedVehicles(context);

        context.SaveChanges();
    }

    /// Три учётные записи: admin / dispatcher / operator (пароли — см. LoginPassword.md)
    private static void SeedUsers(AppDbContext context)
    {
        if (context.Users.Any()) return;

        context.Users.AddRange(
            new User
            {
                Username = "admin",
                PasswordHash = HashPassword("admin123"),
                FullName = "Администратор Системы",
                Role = "Admin"
            },
            new User
            {
                Username = "dispatcher",
                PasswordHash = HashPassword("dispatch123"),
                FullName = "Иван Диспетчеров",
                Role = "Dispatcher"
            },
            new User
            {
                Username = "operator",
                PasswordHash = HashPassword("oper123"),
                FullName = "Мария Операторова",
                Role = "Operator"
            }
        );
    }

    /// Два заказчика перевозок
    private static void SeedCustomers(AppDbContext context)
    {
        if (context.Customers.Any()) return;

        context.Customers.AddRange(
            new Customer
            {
                Name = "ООО 'ГрузЭкспресс'",
                ContactPerson = "Петров А.С.",
                Phone = "+7 (495) 123-45-67",
                Email = "cargo@gruzexpress.ru",
                Address = "г. Москва, ул. Садовая, 10",
                Inn = "7701234567"
            },
            new Customer
            {
                Name = "ИП Сидоров",
                ContactPerson = "Сидоров В.П.",
                Phone = "+7 (812) 987-65-43",
                Email = "sidorov@mail.ru",
                Address = "г. Санкт-Петербург, Невский пр., 25",
                Inn = "7801987654"
            }
        );
    }

    /// Два водителя с действующими правами
    private static void SeedDrivers(AppDbContext context)
    {
        if (context.Drivers.Any()) return;

        context.Drivers.AddRange(
            new Driver
            {
                LastName = "Кузнецов",
                FirstName = "Алексей",
                MiddleName = "Викторович",
                LicenseNumber = "77АВ 123456",
                LicenseExpiryDate = new DateOnly(2028, 5, 15),
                BirthDate = new DateOnly(1985, 3, 10),
                HireDate = new DateOnly(2020, 1, 15),
                Phone = "+7 (900) 111-22-33",
                Status = "Active"
            },
            new Driver
            {
                LastName = "Попов",
                FirstName = "Дмитрий",
                MiddleName = "Сергеевич",
                LicenseNumber = "77ВС 654321",
                LicenseExpiryDate = new DateOnly(2027, 11, 20),
                BirthDate = new DateOnly(1990, 7, 22),
                HireDate = new DateOnly(2021, 6, 1),
                Phone = "+7 (901) 222-33-44",
                Status = "Active"
            }
        );
    }

    /// Два транспортных средства: грузовик и фургон
    private static void SeedVehicles(AppDbContext context)
    {
        if (context.Vehicles.Any()) return;

        context.Vehicles.AddRange(
            new Vehicle
            {
                PlateNumber = "А123ВС 77",
                Brand = "КаМАЗ",
                Model = "5490",
                Year = 2020,
                Type = "Truck",
                CapacityKg = 15000,
                Mileage = 120000,
                Vin = "X9T1A2B3C4D5E6F7G",
                Status = "Active"
            },
            new Vehicle
            {
                PlateNumber = "В456КМ 77",
                Brand = "ГАЗель",
                Model = "Next",
                Year = 2021,
                Type = "Van",
                CapacityKg = 1500,
                Mileage = 85000,
                Vin = null,
                Status = "Active"
            }
        );
    }

    /// <summary>
    /// Хэширует пароль алгоритмом PBKDF2 с солью и возвращает Base64-строку.
    /// В реальном приложении соль должна быть уникальной для каждого пользователя
    /// и храниться отдельно.
    /// </summary>
    private static string HashPassword(string password)
    {
        // PBKDF2 с фиксированной солью (для стартовых данных; в продакшене соль уникальна на пользователя)
        var salt = new byte[] { 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88, 0x99, 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF, 0x00 };
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }
}
