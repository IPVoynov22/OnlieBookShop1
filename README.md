# OnlineBookShop

ASP.NET Core 9 MVC онлайн книжарница + отделно REST API.

## Архитектура
- `Controllers/` – MVC контролери (HTML изгледи, JWT в бисквитка)
- `Controllers/Api/` – REST API контролери (`[ApiController]`, JSON, JWT в `Authorization: Bearer` хедър)
- `Services/` – бизнес логика (интерфейс + имплементация), ползва се и от MVC, и от API
- `Services/Security/PasswordHasher` – хеширане на пароли (PBKDF2-SHA256, 100 000 итерации, уникална сол)
- `Models/Dtos/` – DTO обекти за API-то (не се връщат EF моделите и `PasswordHash`)

## REST API
| Метод | Адрес | Достъп |
|---|---|---|
| POST | `/api/auth/register` | всички |
| POST | `/api/auth/login` → JWT токен | всички |
| GET | `/api/books?search=&category=&page=1&pageSize=8` | всички |
| GET | `/api/books/{id}` | всички |
| POST / PUT / DELETE | `/api/books`, `/api/books/{id}` | Admin |
| GET | `/api/categories`, `/api/categories/{id}` | всички |
| POST / PUT / DELETE | `/api/categories`, `/api/categories/{id}` | Admin |
| POST | `/api/orders` | всички |
| GET | `/api/orders`, `/api/orders/{id}` | Admin |
| PUT | `/api/orders/{id}/approve`, `/api/orders/{id}/reject` | Admin |

## Тестове
```
dotnet test
```
