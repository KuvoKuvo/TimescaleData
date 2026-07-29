# Timescale Data Processing WebAPI (.NET 10)

Высокопроизводительное WebAPI-приложение для загрузки, парсинга, хранения и анализа данных временных рядов (Timescale processing) из CSV-файлов.

## Особенности и архитектура

Приложение спроектировано по принципам **Clean Architecture** с разделением ответственности на независимые слои:

- **`TimescaleData.Domain`**: Чистые сущности и контракты репозиториев без внешних зависимостей.
- **`TimescaleData.Application`**: Бизнес-логика, оптимизированный потоковый CSV-парсер, расчёт метрик и валидация (`FluentValidation`). Не зависит от EF Core / DbContext.
- **`TimescaleData.Infrastructure`**: Слой DAL. Использует `EF Core` + `PostgreSQL`.
- **`TimescaleData.Api`**: Controllers, `GlobalExceptionHandler` и интерактивный Swagger UI.

### Оптимизации производительности:
1. **Zero-Allocation / Stream Parsing**: Чтение CSV производится потоково через `StreamReader` + `ReadOnlySpan<char>` без вызова `string.Split()` и без замусоривания кучи.
2. **Single-Pass Aggregations**: Статистика (Min, Max, Avg, Delta) вычисляется за 1 проход по массиву $O(N)$.

---

## 📝 Формат входных данных CSV

Файл должен выглядеть примерно так:

```csv
Date;ExecutionTime;Value
2026-07-29T12:00:00.0000000Z;1.5;42.0
2026-07-29T12:00:05.0000000Z;2.1;18.5
```

## 🛠 Быстрый запуск через Docker Compose

Для запуска приложения и базы данных PostgreSQL достаточно выполнить в корне проекта:

```bash
docker compose up -d --build.
```

После этого API и Swagger UI будут доступны по адресу:
http://localhost:8080/swagger

(При старте приложения миграции базы данных применяются автоматически).

## Запуск автотестов
Для выполнения Unit-тестов запустите команду:

```bash
dotnet test
```
