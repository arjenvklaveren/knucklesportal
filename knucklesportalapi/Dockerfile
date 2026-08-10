FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["KnucklesPortalApi.Main/knucklesportalapi.csproj", "KnucklesPortalApi.Main/"]
COPY ["KnucklesPortalApi.Core/KnucklesPortalApi.Core.csproj", "KnucklesPortalApi.Core/"]
COPY ["KnucklesPortalApi.Infrastructure/KnucklesPortalApi.Infrastructure.csproj", "KnucklesPortalApi.Infrastructure/"]
COPY ["KnucklesPortalApi.Migrations/KnucklesPortalApi.Migrations.csproj", "KnucklesPortalApi.Migrations/"]
RUN dotnet restore "KnucklesPortalApi.Main/knucklesportalapi.csproj"

COPY . .
RUN dotnet publish "KnucklesPortalApi.Main/knucklesportalapi.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    -p:PublishAot=false \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
COPY --from=build /src/KnucklesPortalApi.Main/global-bundle.pem ./global-bundle.pem
ENTRYPOINT ["dotnet", "knucklesportalapi.dll"]
