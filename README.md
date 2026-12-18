# TaskHub

**TaskHub** — вебзастосунок для керування персональними завданнями, розроблений на платформі **ASP.NET Core (.NET 8)**. Проєкт дозволяє користувачам організовувати власні завдання, відстежувати їх виконання та керувати особистим списком справ.

## 📸 Screenshots

<!-- Додай сюди скриншоти інтерфейсу -->

### Список активних завдань
<img width="1891" height="897" alt="image" src="https://github.com/user-attachments/assets/bfc5def4-fdc0-4688-9abc-910ebf1eacfb" />

### Список виконаних завдань
<img width="1897" height="892" alt="image" src="https://github.com/user-attachments/assets/2587c639-0f61-4949-8b8a-b3d6eded72eb" />

### Створення завдання
<img width="1900" height="903" alt="image" src="https://github.com/user-attachments/assets/18dc51ae-6e8e-4908-a8d3-25a74f52c175" />

### Деталі завдання
<img width="1877" height="900" alt="image" src="https://github.com/user-attachments/assets/2931c3ba-2862-4a87-be1d-721850cea5c3" />

### Авторизація
<img width="1900" height="907" alt="image" src="https://github.com/user-attachments/assets/032b9c9c-3f41-46f2-b128-5cd76d244a94" />

### Статистика
<img width="1882" height="905" alt="image" src="https://github.com/user-attachments/assets/42e24da5-cebf-4c7a-a94b-dc487d1950b1" />


---

## 🚀 Основний функціонал

### 🔐 Авторизація та безпека
- Реєстрація та авторизація користувачів.
- Підтвердження Email через Gmail API.
- Повторне надсилання коду підтвердження.
- JWT Authentication.
- Refresh Token Authentication.
- Автоматичне оновлення Access Token через Middleware.
- Зберігання токенів у HttpOnly Cookies.
- Валідація паролів та контроль доступу до користувацьких даних.

### 📋 Керування завданнями
- Створення, редагування та видалення завдань.
- Перегляд списку завдань.
- Фільтрація за статусом виконання.
- Позначення завдань як виконаних або невиконаних.
- Індивідуальне керування завданнями для кожного користувача.

---

## 🏗 Архітектура проєкту

Проєкт побудований із використанням принципів **Clean Architecture**, що забезпечує розділення відповідальностей між основними шарами застосунку.

| Проєкт | Призначення |
|---|---|
| **TaskHub.Core** | Доменний шар: сутності, переліки та доменні моделі. |
| **TaskHub.Application** | Бізнес-логіка: Commands, Queries, Handlers, DTO, Validators та Interfaces. |
| **TaskHub.Infrastructure** | Інфраструктура: Entity Framework Core, репозиторії, робота з базою даних, Gmail API та сервіси автентифікації. |
| **TaskHub.MVC** | Презентаційний шар: ASP.NET Core MVC, Controllers, Razor Views, Middleware та Cookie Management. |

---

## 🛠 Технологічний стек

**Backend**
- C#
- .NET 8
- ASP.NET Core MVC
- Entity Framework Core
- MediatR
- AutoMapper
- FluentValidation
- LINQ

**Database**
- PostgreSQL
- SQL Server

**Authentication & Security**
- JWT
- Refresh Tokens
- HttpOnly Cookies
- Gmail API

**Tools**
- Git
- GitHub
- Docker

---

## 🧩 Використані архітектурні підходи та патерни

- Clean Architecture
- CQRS (Command Query Responsibility Segregation)
- Repository Pattern
- Mediator Pattern
- Dependency Injection
- Separation of Concerns
- Middleware Pipeline

---

## 🔒 Безпека

У застосунку реалізовано декілька механізмів захисту:
- JWT Access Tokens для автентифікації.
- Refresh Tokens для оновлення сесій.
- HttpOnly Cookies для зберігання токенів.
- Email Verification для підтвердження облікових записів.
- Перевірка прав доступу до персональних завдань.

---

## 📌 Статус розробки

Проєкт перебуває в активній розробці та створений з навчальною метою для практичного застосування сучасних підходів до розробки вебзастосунків на платформі .NET.

---

## 👨‍💻 Автор

**Stanislav Kopyciak**
