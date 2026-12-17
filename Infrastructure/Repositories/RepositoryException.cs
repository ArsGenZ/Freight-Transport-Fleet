using System;

namespace FreightTransportFleet.Infrastructure.Repositories;

/// <summary>
/// Исключение, выбрасываемое при ошибках работы с репозиторием
/// (конфликты, отсутствие записи, обрыв соединения с базой данных).
/// </summary>
public class RepositoryException : Exception
{
    public RepositoryException() { }

    public RepositoryException(string message) : base(message) { }

    public RepositoryException(string message, Exception inner) : base(message, inner) { }
}
