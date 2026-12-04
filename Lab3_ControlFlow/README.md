# Лабораторна робота №3

**Інженерія програмного забезпечення**

Умовні оператори та цикли в C#: алгоритмічні конструкції

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Використати if, switch і цикли for, while та do...while.

Програма перевіряє кілька значень score, визначає рівень складності та виводить послідовність у двох напрямках. Цикл введення завершується на 0, а додатковий режим перевіряє парність, обчислює суму від 1 до N і визначає пору року.

## Реалізація

[Program.cs](Program.cs)

```csharp
foreach (int score in new[] { 15, 10, 7 })
{
    if (score > 10)
        Console.WriteLine($"Score {score}: above 10");
    else
        Console.WriteLine($"Score {score}: 10 or below");
}
```

## Запуск і перевірка

У цій папці з .NET 10 SDK виконайте команду.

```powershell
dotnet run --project Lab03.csproj -- --practice
```

Для прикладу введіть кілька цілих чисел і 0, потім N = 8 і номер місяця 12.

## Результат

Під час перевірки одержано суму парних чисел 650, суму від 1 до 8, що дорівнює 36, і відповідь Winter для місяця 12.

[Повний звіт у Word](Report.docx)

[Повний вивід запуску](result.txt)

```text
Не удалось добавить "C:\Users\vicek\AppData\Local\Packages\openai.codex_2p2nqsd0c76g0\AC\#!sandbox.{f0ae1807-7489-47f7-83b2-9732a047140c}\Temp\.dotnet\tools" в переменную среды PATH. Добавьте этот каталог в PATH, чтобы использовать средства, установленные с помощью команды dotnet tool install.
Score 15: above 10
Score 10: 10 or below
Score 7: 10 or below
Medium
for: 1 2 3 4 5
while: 5 4 3 2 1
Sum of even numbers from 1 to 50: 650
Enter a whole number (0 to exit): Please enter a whole number.
Enter a whole number (0 to exit): Entered: 4
```

## Контрольне запитання

**Який цикл виконує тіло до першої перевірки умови?**

do…while.
