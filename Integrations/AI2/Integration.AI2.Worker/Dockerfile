
# Base runtime image
FROM mehrta20/dotnet-aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app

# Build stage
FROM mehrta20/dotnet-sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files for restore
COPY ["Integrations/AI2/Integration.AI2.Worker/Integration.AI2.Worker.csproj", "Integrations/AI2/Integration.AI2.Worker/"]
COPY ["Integrations/AI2/Integration.AI2.Data/Integration.AI2.Data.csproj", "Integrations/AI2/Integration.AI2.Data/"]
COPY ["Integrations/AI2/Integration.AI2.Entity/Integration.AI2.Entity.csproj", "Integrations/AI2/Integration.AI2.Entity/"]
COPY ["Integrations/AI2/Integration.AI2.Service/Integration.AI2.Service.csproj", "Integrations/AI2/Integration.AI2.Service/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]

# Restore
RUN dotnet restore "./Integrations/AI2/Integration.AI2.Worker/Integration.AI2.Worker.csproj"

# Copy source
COPY . .

WORKDIR "/src/Integrations/AI2/Integration.AI2.Worker/"

# Build
RUN dotnet build "./Integration.AI2.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Integration.AI2.Worker.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# Final image
FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "VatanAI.Integration.AI2.Worker.dll"]