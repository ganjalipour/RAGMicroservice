
FROM mehrta20/dotnet-aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app

# This stage is used to build the service project
FROM mehrta20/dotnet-sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Integrations/AI2/Integration.AI2.InternalApi/Integration.AI2.InternalApi.csproj", "Integrations/AI2/Integration.AI2.InternalApi/"]


RUN dotnet restore "./Integrations/AI2/Integration.AI2.InternalApi/Integration.AI2.InternalApi.csproj"
COPY . .
WORKDIR "/src/Integrations/AI2/Integration.AI2.InternalApi"
RUN dotnet build "./Integration.AI2.InternalApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Integration.AI2.InternalApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VatanAI.Integration.AI2.InternalApi.dll"]