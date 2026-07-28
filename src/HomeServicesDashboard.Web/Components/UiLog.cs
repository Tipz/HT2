using Microsoft.Extensions.Logging;

namespace HomeServicesDashboard.Web.Components;

internal static partial class UiLog
{
    [LoggerMessage(EventId = 3001, Level = LogLevel.Error, Message = "Dashboard data loading failed")]
    public static partial void DashboardLoadingFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Error, Message = "Catalog management operation failed")]
    public static partial void CatalogOperationFailed(ILogger logger, Exception exception);
}
