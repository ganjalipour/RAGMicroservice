
# Base runtime image
FROM mehrta20/dotnet-aspnet:10.0 AS base

# Build stage
FROM mehrta20/dotnet-sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files for restore
COPY ["Integrations/Bale/Integration.Bale.PublicApi/Integration.Bale.PublicApi.csproj", "Integrations/Bale/Integration.Bale.PublicApi/"]
COPY ["Integrations/Bale/Integration.Bale.Common/Integration.Bale.Common.csproj", "Integrations/Bale/Integration.Bale.Common/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]
COPY ["Shared/Shared.Grpc/Shared.Grpc.csproj", "Shared/Shared.Grpc/"]

# Restore
RUN dotnet restore "./Integrations/Bale/Integration.Bale.PublicApi/Integration.Bale.PublicApi.csproj"

# Copy source
COPY . .

WORKDIR "/src/Integrations/Bale/Integration.Bale.PublicApi/"

# Build
RUN dotnet build "./Integration.Bale.PublicApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Integration.Bale.PublicApi.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# Final image
FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "VatanAI.Integration.Bale.PublicApi.dll"]