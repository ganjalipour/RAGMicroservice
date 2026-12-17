
FROM mehrta20/dotnet-aspnet:10.0 AS base
EXPOSE 8080

# This stage is used to build the service project
FROM mehrta20/dotnet-sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy all project files for restore
COPY ["Integrations/AI2/Integration.AI2.PublicApi/Integration.AI2.PublicApi.csproj", "Integrations/AI2/Integration.AI2.PublicApi/"]
COPY ["Integrations/AI2/Integration.AI2.Data/Integration.AI2.Data.csproj", "Integrations/AI2/Integration.AI2.Data/"]
COPY ["Integrations/AI2/Integration.AI2.Entity/Integration.AI2.Entity.csproj", "Integrations/AI2/Integration.AI2.Entity/"]
COPY ["Integrations/AI2/Integration.AI2.Service/Integration.AI2.Service.csproj", "Integrations/AI2/Integration.AI2.Service/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]
COPY ["Shared/Shared.Grpc/Shared.Grpc.csproj", "Shared/Shared.Grpc/"]


RUN dotnet restore "./Integrations/AI2/Integration.AI2.PublicApi/Integration.AI2.PublicApi.csproj"
COPY . .
WORKDIR "/src/Integrations/AI2/Integration.AI2.PublicApi/"
RUN dotnet build "./Integration.AI2.PublicApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Integration.AI2.PublicApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VatanAI.Integration.AI2.PublicApi.dll"]
