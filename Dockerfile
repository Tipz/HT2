FROM mcr.microsoft.com/dotnet/sdk:10.0.302 AS build
WORKDIR /source

COPY global.json Directory.Build.props Directory.Packages.props HomeServicesDashboard.slnx ./
RUN test "$(dotnet --version)" = "$(sed -n 's/.*"version"[[:space:]]*:[[:space:]]*"\([^"]*\)".*/\1/p' global.json)"

COPY src/HomeServicesDashboard.Domain/HomeServicesDashboard.Domain.csproj src/HomeServicesDashboard.Domain/
COPY src/HomeServicesDashboard.Application/HomeServicesDashboard.Application.csproj src/HomeServicesDashboard.Application/
COPY src/HomeServicesDashboard.Infrastructure/HomeServicesDashboard.Infrastructure.csproj src/HomeServicesDashboard.Infrastructure/
COPY src/HomeServicesDashboard.Web/HomeServicesDashboard.Web.csproj src/HomeServicesDashboard.Web/
COPY tests/HomeServicesDashboard.UnitTests/HomeServicesDashboard.UnitTests.csproj tests/HomeServicesDashboard.UnitTests/
COPY tests/HomeServicesDashboard.IntegrationTests/HomeServicesDashboard.IntegrationTests.csproj tests/HomeServicesDashboard.IntegrationTests/
COPY tests/HomeServicesDashboard.ComponentTests/HomeServicesDashboard.ComponentTests.csproj tests/HomeServicesDashboard.ComponentTests/
RUN dotnet restore HomeServicesDashboard.slnx

COPY . .
RUN dotnet publish src/HomeServicesDashboard.Web/HomeServicesDashboard.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false
RUN set -eu; \
    blazor_asset=/app/publish/wwwroot/_framework/blazor.web.js; \
    framework_asset=/root/.nuget/packages/microsoft.aspnetcore.app.internal.assets/10.0.10/_framework/blazor.web.js; \
    manifest=/app/publish/HomeServicesDashboard.Web.staticwebassets.endpoints.json; \
    if [ ! -s "$blazor_asset" ] && [ -s "$framework_asset" ]; then \
        echo "Restoring blazor.web.js from Microsoft.AspNetCore.App.Internal.Assets 10.0.10"; \
        mkdir -p "$(dirname "$blazor_asset")"; \
        cp "$framework_asset" "$blazor_asset"; \
    fi; \
    if [ ! -s "$blazor_asset" ]; then \
        echo "Required Blazor Server asset is missing: $blazor_asset" >&2; \
        exit 1; \
    fi; \
    if [ ! -s "$manifest" ]; then \
        echo "Static web assets manifest is missing or empty: $manifest" >&2; \
        exit 1; \
    fi; \
    if ! grep -Fq '"Route":"_framework/blazor.web.js"' "$manifest"; then \
        echo "Route _framework/blazor.web.js is missing from $manifest" >&2; \
        exit 1; \
    fi

FROM mcr.microsoft.com/dotnet/aspnet:10.0.10 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    Database__ConnectionString="Data Source=/app/data/home-services.db" \
    Database__ApplyMigrationsAtStartup=true \
    Database__SeedDemoData=false

RUN mkdir -p /app/data && chown $APP_UID:$APP_UID /app/data
COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .
USER $APP_UID

VOLUME ["/app/data"]
EXPOSE 8080

ENTRYPOINT ["dotnet", "HomeServicesDashboard.Web.dll"]
