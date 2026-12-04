# Лабораторна робота №4

**Інженерія програмного забезпечення**

Масиви та колекції у C#: структура даних і обробка списків

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Навчитися обробляти масиви та списки List<T>.

Прохід масивом обчислює статистику. Список цін демонструє Add, Remove, Count, Contains і фільтрацію, а режим --grades зчитує п’ять оцінок.

## Реалізація

[Lab4_Arrays.cs](Lab4_Arrays.cs)

```csharp
int sum = 0;
int max = numbers[0];
for (int i = 0; i < numbers.Length; i++)
{
    int number = numbers[i];
    Console.WriteLine($"numbers[{i}] = {number}");
    sum += number;
    if (number > max)
        max = number;
}
```

## Запуск і перевірка

У цій папці з .NET 10 SDK виконайте команду.

```powershell
dotnet run --project Lab04.csproj -- --grades
```

На запит введіть п’ять оцінок від 0 до 100.

## Результат

Для масиву одержано суму 55 і максимум 21. Після видалення 12 фільтрування залишило ціни 20 і 35. Середнє п’яти введених оцінок дорівнює 89.

[Повний звіт у Word](Report.docx)

[Повний вивід запуску](result.txt)

```text
Не удалось добавить "C:\Users\vicek\AppData\Local\Packages\openai.codex_2p2nqsd0c76g0\AC\#!sandbox.{d4ae9277-6c09-42ea-b39b-263be44f5a7f}\Temp\.dotnet\tools" в переменную среды PATH. Добавьте этот каталог в PATH, чтобы использовать средства, установленные с помощью команды dotnet tool install.
numbers[0] = 8
numbers[1] = 14
numbers[2] = 3
numbers[3] = 21
numbers[4] = 9
Sum: 55; average: 11,0; max: 21
Hello, Olena
Hello, Maksym
Hello, Ira
```

## Контрольне запитання

**Чим відрізняються масив і List<T>?**

Масив має фіксовану довжину, а елементи списку можна додавати й видаляти.
