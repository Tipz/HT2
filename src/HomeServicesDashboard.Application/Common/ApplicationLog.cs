using Microsoft.Extensions.Logging;

namespace HomeServicesDashboard.Application.Common;

internal static partial class ApplicationLog
{
    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "Service {ServiceId} created")]
    public static partial void ServiceCreated(ILogger logger, Guid serviceId);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = "Service {ServiceId} updated")]
    public static partial void ServiceUpdated(ILogger logger, Guid serviceId);

    [LoggerMessage(EventId = 1003, Level = LogLevel.Information, Message = "Service {ServiceId} deleted")]
    public static partial void ServiceDeleted(ILogger logger, Guid serviceId);

    [LoggerMessage(EventId = 1004, Level = LogLevel.Information, Message = "Service {ServiceId} activity changed to {IsActive}")]
    public static partial void ServiceActivityChanged(ILogger logger, Guid serviceId, bool isActive);

    [LoggerMessage(EventId = 1101, Level = LogLevel.Information, Message = "Category {CategoryId} created")]
    public static partial void CategoryCreated(ILogger logger, Guid categoryId);

    [LoggerMessage(EventId = 1102, Level = LogLevel.Information, Message = "Category {CategoryId} updated")]
    public static partial void CategoryUpdated(ILogger logger, Guid categoryId);

    [LoggerMessage(EventId = 1103, Level = LogLevel.Information, Message = "Category {CategoryId} deleted")]
    public static partial void CategoryDeleted(ILogger logger, Guid categoryId);
}
