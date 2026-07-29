# Сборка приложения
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Копирует csproj файлы и восстанавливает зависимости
COPY ["TimescaleData.Api/TimescaleData.Api.csproj", "TimescaleData.Api/"]
COPY ["TimescaleData.Application/TimescaleData.Application.csproj", "TimescaleData.Application/"]
COPY ["TimescaleData.Domain/TimescaleData.Domain.csproj", "TimescaleData.Domain/"]
COPY ["TimescaleData.Infrastructure/TimescaleData.Infrastructure.csproj", "TimescaleData.Infrastructure/"]

RUN dotnet restore "TimescaleData.Api/TimescaleData.Api.csproj"

# Копирует остальные исходные файлы и собирает проект
COPY . .
WORKDIR "/src/TimescaleData.Api"
RUN dotnet publish "TimescaleData.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Финальный образ для запуска
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "TimescaleData.Api.dll"]