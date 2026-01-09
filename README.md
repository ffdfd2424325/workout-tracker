# Workout Reminder App

WPF приложение для напоминаний о тренировках с отслеживанием активности, веса и тренировок.

## 📋 Описание

Десктопное приложение на Windows для управления тренировками, которое позволяет:
- Создавать и управлять напоминаниями о тренировках
- Записывать тренировки
- Отслеживать активность
- Записывать вес
- Получать текущее время из интернета

## ✨ Основные возможности

- ⏰ **Напоминания о тренировках** - Создание и управление напоминаниями
- 💪 **Запись тренировок** - Сохранение информации о выполненных тренировках
- 🏃 **Отслеживание активности** - Запись различных видов активности
- ⚖️ **Отслеживание веса** - Ведение истории веса
- 🕐 **Текущее время** - Получение точного времени из интернета
- 💾 **База данных** - Хранение данных в PostgreSQL или SQLite
- 🎨 **WPF интерфейс** - Современный пользовательский интерфейс

## 🛠 Технологии

- **.NET Framework 4.8** - Платформа разработки
- **WPF (Windows Presentation Foundation)** - UI фреймворк
- **Entity Framework Core 3.1.32** - ORM для работы с базой данных
- **PostgreSQL** - Основная база данных (Npgsql)
- **SQLite** - Альтернативная база данных
- **C#** - Язык программирования

## 📦 Требования

### Системные требования

- **Windows 7/8/10/11**
- **.NET Framework 4.8** или выше
- **Visual Studio 2019/2022** (для разработки)
- **PostgreSQL** (опционально, для использования PostgreSQL)

### NuGet пакеты

Все зависимости указаны в `packages.config` и будут автоматически восстановлены при открытии проекта в Visual Studio.

Основные зависимости:
- EntityFramework 6.5.1
- Microsoft.EntityFrameworkCore 3.1.32
- Npgsql.EntityFrameworkCore.PostgreSQL 3.1.18
- System.Data.SQLite 1.0.118.0
- Serilog 4.0.1

## 🚀 Установка и запуск

### 1. Клонирование репозитория

```bash
git clone <repository-url>
cd WorkoutReminderApp
```

### 2. Восстановление NuGet пакетов

Откройте решение `WorkoutReminderApp.sln` в Visual Studio. NuGet пакеты будут автоматически восстановлены.

Или используйте Package Manager Console:

```powershell
Update-Package -reinstall
```

### 3. Настройка базы данных

#### Вариант 1: PostgreSQL

1. Установите PostgreSQL
2. Создайте базу данных `WorkoutReminderDB`
3. Обновите строку подключения в `ApplicationDbContext.cs`:

```csharp
optionsBuilder.UseNpgsql("Host=localhost;Database=WorkoutReminderDB;Username=postgres;Password=YOUR_PASSWORD");
```

4. Примените миграции:

```powershell
Update-Database
```

#### Вариант 2: SQLite

Измените строку подключения в `ApplicationDbContext.cs`:

```csharp
optionsBuilder.UseSqlite("Data Source=WorkoutReminderDB.db");
```

### 4. Запуск приложения

1. Откройте `WorkoutReminderApp.sln` в Visual Studio
2. Нажмите `F5` или выберите `Debug > Start Debugging`
3. Или соберите Release версию и запустите `WorkoutReminderApp.exe`

## 📁 Структура проекта

```
WorkoutReminderApp/
├── WorkoutReminderApp/
│   ├── Core/
│   │   └── Models/              # Модели данных
│   │       ├── Workout.cs       # Модель тренировки
│   │       ├── Activity.cs      # Модель активности
│   │       ├── Weight.cs        # Модель веса
│   │       ├── Reminder.cs      # Модель напоминания
│   │       ├── WorkoutRecord.cs
│   │       ├── ActivityRecord.cs
│   │       └── WeightRecord.cs
│   ├── Data/
│   │   └── ApplicationDbContext.cs  # Контекст базы данных
│   ├── Infrastructure/
│   │   └── Repositories/        # Репозитории для работы с данными
│   │       ├── FileWorkoutRepository.cs
│   │       ├── FileActivityRepository.cs
│   │       └── FileWeightRepository.cs
│   ├── Interfaces/              # Интерфейсы репозиториев
│   │   ├── IWorkoutRepository.cs
│   │   ├── IActivityRepository.cs
│   │   └── IWeightRepository.cs
│   ├── Migrations/              # Миграции Entity Framework
│   ├── UI/                      # WPF окна и страницы
│   │   ├── MainWindow.xaml      # Главное окно
│   │   ├── WorkoutReminderView.xaml
│   │   ├── ActivityRecordView.xaml
│   │   └── WeightRecordView.xaml
│   ├── Properties/              # Свойства проекта
│   ├── App.xaml                 # Точка входа приложения
│   ├── App.xaml.cs
│   ├── TimeService.cs           # Сервис для получения времени
│   ├── WorkoutReminderApp.csproj
│   ├── App.config
│   └── WorkoutReminderDB.sql    # SQL скрипт для создания БД
├── packages/                    # NuGet пакеты
└── WorkoutReminderApp.sln       # Решение Visual Studio
```

## 🏗 Архитектура

### Модели данных

- **Workout** - Тренировка
- **Activity** - Активность
- **Weight** - Вес
- **Reminder** - Напоминание о тренировке

### Репозитории

Приложение использует паттерн Repository для работы с данными:
- `IWorkoutRepository` / `FileWorkoutRepository`
- `IActivityRepository` / `FileActivityRepository`
- `IWeightRepository` / `FileWeightRepository`

### Сервисы

- **TimeService** - Получение текущего времени из интернета (часовой пояс: Europe/Moscow)

## 🎮 Использование

### Создание напоминания

1. Откройте приложение
2. Перейдите на вкладку "Напоминания"
3. Нажмите "Добавить напоминание"
4. Введите название и выберите дату/время
5. Сохраните

### Запись тренировки

1. Перейдите на вкладку "Тренировки"
2. Заполните информацию о тренировке
3. Сохраните запись

### Отслеживание веса

1. Перейдите на вкладку "Вес"
2. Введите текущий вес
3. Сохраните запись

### Отслеживание активности

1. Перейдите на вкладку "Активность"
2. Заполните информацию об активности
3. Сохраните запись

## 🔧 Настройка

### Изменение часового пояса

В файле `MainWindow.xaml.cs` измените часовой пояс:

```csharp
var currentTime = await _timeService.GetCurrentTimeAsync("Europe/Moscow");
```

### Изменение строки подключения к БД

В файле `ApplicationDbContext.cs` измените строку подключения:

```csharp
optionsBuilder.UseNpgsql("Host=localhost;Database=WorkoutReminderDB;Username=postgres;Password=YOUR_PASSWORD");
```

## 🧪 Миграции базы данных

### Создание новой миграции

```powershell
Add-Migration MigrationName
```

### Применение миграций

```powershell
Update-Database
```

### Откат миграции

```powershell
Update-Database -Migration PreviousMigrationName
```

## 📝 База данных

### Структура таблиц

- **Workouts** - Тренировки
- **Activities** - Активности
- **Weights** - Записи веса
- **Reminders** - Напоминания

### SQL скрипт

Файл `WorkoutReminderDB.sql` содержит SQL скрипт для создания базы данных вручную (если необходимо).

## 🐛 Устранение неполадок

### Проблема: Не удается подключиться к базе данных

**Решение:**
1. Проверьте, что PostgreSQL запущен (если используете PostgreSQL)
2. Проверьте строку подключения в `ApplicationDbContext.cs`
3. Убедитесь, что база данных создана
4. Примените миграции: `Update-Database`

### Проблема: NuGet пакеты не восстанавливаются

**Решение:**
```powershell
# В Package Manager Console
Update-Package -reinstall
```

Или в Visual Studio:
1. Правый клик на решение
2. "Restore NuGet Packages"

### Проблема: Ошибка компиляции

**Решение:**
1. Убедитесь, что установлен .NET Framework 4.8
2. Восстановите NuGet пакеты
3. Очистите решение: `Build > Clean Solution`
4. Пересоберите: `Build > Rebuild Solution`

### Проблема: Время не отображается

**Решение:**
1. Проверьте подключение к интернету
2. Проверьте настройки часового пояса в коде
3. Проверьте логи приложения

## 📝 Лицензия

Этот проект создан в образовательных целях.

## 👥 Авторы

Проект разработан для управления тренировками и напоминаний о них.

## 🤝 Вклад в проект

Приветствуются любые улучшения и дополнения! Создавайте Issues и Pull Requests.

## 📞 Контакты

По вопросам и предложениям создавайте Issues в репозитории.

---

**Примечание**: Для работы приложения требуется подключение к интернету для получения текущего времени. База данных может быть настроена на PostgreSQL или SQLite в зависимости от ваших предпочтений.
