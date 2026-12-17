# Note: Context of this Dockerfile is /backend directory!

FROM mehrta20/dotnet-aspnet:10.0 AS base
EXPOSE 8080

# This stage is used to build the service project
FROM mehrta20/dotnet-sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy all project files for restore
COPY ["Core/Core.PublicApi/Core.PublicApi.csproj", "Core/Core.PublicApi/"]
COPY ["Core/Core.Data/Core.Data.csproj", "Core/Core.Data/"]
COPY ["Core/Core.Entity/Core.Entity.csproj", "Core/Core.Entity/"]
COPY ["Core/Core.Service/Core.Service.csproj", "Core/Core.Service/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]
COPY ["Shared/Shared.Grpc/Shared.Grpc.csproj", "Shared/Shared.Grpc/"]
# RUN dotnet nuget remove source nuget.org || true
# RUN dotnet nuget add source https://mirror.abrha.net/repository/nuget/index.json --name ParspackMirror
# RUN dotnet nuget add source https://package-mirror.liara.ir/repository/nuget/index.json --name LiaraMirror
# RUN dotnet nuget add source repo.hmirror.ir/nuget --name HamraveshMirror
RUN dotnet restore "./Core/Core.PublicApi/Core.PublicApi.csproj"
COPY . .
WORKDIR "/src/Core/Core.PublicApi"
RUN dotnet build "./Core.PublicApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Core.PublicApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final

WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VatanAI.Core.PublicApi.dll"]
