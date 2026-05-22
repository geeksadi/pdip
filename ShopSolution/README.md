# ShopApi — REST WebAPI (N-Layer Architecture)

## Структура проєкту

```
ShopApi.sln
├── ShopApi.Domain/          — сутності (Entity)
├── ShopApi.Application/     — інтерфейси, сервіси, DTO
├── ShopApi.Infrastructure/  — EF Core, репозиторії, SQLite
└── ShopApi.WebApi/          — контролери, middleware, Program.cs
```

## Запуск

```bash
cd ShopApi.WebApi
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Swagger UI: **http://localhost:5000/swagger**

## Endpoints

| Метод | URL | Дія |
|---|---|---|
| GET | /api/customers | Всі покупці |
| GET | /api/customers/{id} | Покупець по ID |
| POST | /api/customers | Створити |
| PUT | /api/customers/{id} | Оновити |
| DELETE | /api/customers/{id} | Видалити |

Аналогічно для: `/api/categories`, `/api/products`, `/api/orders`, `/api/reviews`, `/api/orders/{id}/items`
