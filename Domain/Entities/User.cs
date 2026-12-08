using System;
using System.Collections.Generic;

namespace FreightTransportFleet.Domain.Entities;

/// <summary>
/// Пользователи системы и их роли
/// </summary>
public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    /// <summary>
    /// PBKDF2-хэш пароля (Base64), соль внутри строки
    /// </summary>
    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Role { get; set; } = null!;

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
