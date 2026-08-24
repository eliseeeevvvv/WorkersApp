# WorkersApp

Приложение для работы с сотрудниками и рабочими местами.

##  Технологии

- C#
- WPF (Windows Presentation Foundation)
- Entity Framework Core
- Microsoft SQL Server

##  Возможности

- Управление сотрудниками
- Управление рабочими местами
- Добавление и изменение данных
- Удаление данных
- Работа с базой данных через Entity Framework Core

##  Запуск проекта

1. Клонировать репозиторий.
2. Открыть проект в Visual Studio.
3. Настроить подключение к базе данных в `appsettings.json`.
4. Установить необходимые NuGet-пакеты.
5. Запустить приложение.

##  Подключение к базе данных

В `appsettings.json` необходимо указать собственную строку подключения:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YourServer;Database=Workers;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```
An application for managing employees and workplaces.

## 🛠 Technologies

- C#
- WPF (Windows Presentation Foundation)
- Entity Framework Core
- Microsoft SQL Server


##  Features

- Employee management
- Workplace management
- Adding and updating data
- Deleting data
- Database operations using Entity Framework Core

##  Getting Started

1. Clone the repository.
2. Open the project in Visual Studio.
3. Configure the database connection in `appsettings.json`.
4. Install the required NuGet packages.
5. Run the application.

##  Database Configuration

You need to specify your own database connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YourServer;Database=Workers;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
