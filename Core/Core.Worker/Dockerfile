
# Base runtime image
FROM mehrta20/dotnet-aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app

# Build stage
FROM mehrta20/dotnet-sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files for restore
COPY ["Core/Core.Worker/Core.Worker.csproj", "Core/Core.Worker/"]
COPY ["Core/Core.Data/Core.Data.csproj", "Core/Core.Data/"]
COPY ["Core/Core.Entity/Core.Entity.csproj", "Core/Core.Entity/"]
COPY ["Core/Core.Service/Core.Service.csproj", "Core/Core.Service/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]

# Restore
RUN dotnet restore "./Core/Core.Worker/Core.Worker.csproj"

# Copy source
COPY . .

WORKDIR "/src/Core/Core.Worker"

# Build
RUN dotnet build "Core.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Core.Worker.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# Final image
FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "VatanAI.Core.Worker.dll"]