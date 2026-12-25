namespace FreightTransportFleet.WPF.Services;

/// <summary>
/// Сервис прав доступа на основе ролей пользователей.
/// </summary>
public static class RolePermissionService
{
    /// <summary>Может ли пользователь видеть раздел "Пользователи"</summary>
    public static bool CanViewUsers(string? role) => role == "Admin";

    /// <summary>Может ли пользователь видеть любой раздел кроме Пользователей</summary>
    public static bool CanViewAllExceptUsers(string? role)
        => role is "Admin" or "Dispatcher" or "Operator";

    /// <summary>Может ли пользователь добавлять/редактировать/удалять записи (кроме ТО и Заправок)</summary>
    public static bool CanManageStandard(string? role) => role == "Admin";

    /// <summary>Может ли пользователь добавлять/редактировать ТО и Расход топлива</summary>
    public static bool CanManageMaintenanceFuel(string? role)
        => role is "Admin" or "Operator";

    /// <summary>Может ли пользователь добавлять/редактировать рейсы</summary>
    public static bool CanManageTrips(string? role)
        => role is "Admin" or "Operator";

    /// <summary>Может ли пользователь удалять любые записи</summary>
    public static bool CanDelete(string? role) => role == "Admin";

    /// <summary>Может ли пользователь редактировать записи ТО и Заправок</summary>
    public static bool CanEditMaintenanceFuel(string? role)
        => role is "Admin" or "Operator";

    /// <summary>Может ли пользователь добавлять записи ТО и Заправок</summary>
    public static bool CanAddMaintenanceFuel(string? role)
        => role is "Admin" or "Operator";

    /// <summary>Может ли пользователь редактировать рейсы</summary>
    public static bool CanEditTrips(string? role)
        => role is "Admin" or "Operator";

    /// <summary>Может ли пользователь добавлять рейсы</summary>
    public static bool CanAddTrips(string? role)
        => role is "Admin" or "Operator";
}