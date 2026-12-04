# Лабораторна робота №5

**Інженерія програмного забезпечення**

Методи та параметри в C#: передача даних і організація коду

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Використати методи, звичайні параметри, ref та out.

Hello та GreetUser друкують повідомлення, Multiply повертає добуток, AddBonus змінює наявне значення через ref, а Square передає окремий результат через out. Додано методи обробки чисел і рядків.

## Реалізація

[Lab5_Methods.cs](Lab5_Methods.cs)

```csharp
static int SumEven(int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        if (number % 2 == 0)
            sum += number;
    }
    return sum;
}
```

## Запуск і перевірка

У цій папці з .NET 10 SDK виконайте команду.

```powershell
dotnet run --project Lab05.csproj
```

## Результат

Під час запуску Multiply повернув 42, AddBonus збільшив значення до 17, Square повернув 81, а SumEven — 14.

[Повний звіт у Word](Report.docx)

[Повний вивід запуску](result.txt)

```text
Hello, World!
Hello, Olena!
Hello, Maksym!
6 × 7 = 42
Points after ref: 17
Square via out: 81
Sum of even elements: 14
Min: 4; max: 9; average: 7,00
17 is prime: True; 21 is prime: False
Largest element: 11
```

## Контрольне запитання

**У чому різниця між ref і out?**

ref передає наявне значення з можливістю зміни. Метод із out зобов’язаний присвоїти значення параметру перед поверненням.
