FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["knucklesportalapi.csproj", "."]
RUN dotnet restore "knucklesportalapi.csproj"

COPY . .
RUN dotnet publish "knucklesportalapi.csproj" \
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
COPY global-bundle.pem ./global-bundle.pem
ENTRYPOINT ["dotnet", "knucklesportalapi.dll"]
