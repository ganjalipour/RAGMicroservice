# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Integrations/Commerce/Integration.Commerce.InternalApi/Integration.Commerce.InternalApi.csproj", "Integrations/Commerce/Integration.Commerce.InternalApi/"]
COPY ["Integrations/Commerce/Integration.Commerce.Service/Integration.Commerce.Service.csproj", "Integrations/Commerce/Integration.Commerce.Service/"]
COPY ["Integrations/Commerce/Integration.Commerce.Data/Integration.Commerce.Data.csproj", "Integrations/Commerce/Integration.Commerce.Data/"]
COPY ["Integrations/Commerce/Integration.Commerce.Entity/Integration.Commerce.Entity.csproj", "Integrations/Commerce/Integration.Commerce.Entity/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]
COPY ["Shared/Shared.Grpc/Shared.Grpc.csproj", "Shared/Shared.Grpc/"]
RUN dotnet restore "./Integrations/Commerce/Integration.Commerce.InternalApi/Integration.Commerce.InternalApi.csproj"
COPY . .
WORKDIR "/src/Integrations/Commerce/Integration.Commerce.InternalApi"
RUN dotnet build "./Integration.Commerce.InternalApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Integration.Commerce.InternalApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VatanAI.Integration.Commerce.InternalApi.dll"]
