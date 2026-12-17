
# Base runtime image
FROM mehrta20/dotnet-aspnet:10.0 AS base

# Build stage
FROM mehrta20/dotnet-sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files for restore
COPY ["Integrations/Bale/Integration.Bale.BusinessBot/Integration.Bale.BusinessBot.csproj", "Integrations/Bale/Integration.Bale.BusinessBot/"]
COPY ["Integrations/Bale/Integration.Bale.Common/Integration.Bale.Common.csproj", "Integrations/Bale/Integration.Bale.Common/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]
COPY ["Shared/Shared.Grpc/Shared.Grpc.csproj", "Shared/Shared.Grpc/"]

# Restore
RUN dotnet restore "./Integrations/Bale/Integration.Bale.BusinessBot/Integration.Bale.BusinessBot.csproj"

# Copy source
COPY . .

WORKDIR "/src/Integrations/Bale/Integration.Bale.BusinessBot/"

# Build
RUN dotnet build "./Integration.Bale.BusinessBot.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Integration.Bale.BusinessBot.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# Final image
FROM base AS final

RUN apt-get update && \
    apt-get install -y libgssapi-krb5-2 && \
    rm -rf /var/lib/apt/lists/*
WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Integration.Bale.BusinessBot.dll"]