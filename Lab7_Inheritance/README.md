# Лабораторна робота №7

**Інженерія програмного забезпечення**

Наслідування та поліморфізм у C#: повторне використання та розширення коду

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Продемонструвати наслідування, перевизначення та поліморфний виклик.

Warrior, Mage і Healer успадковують Character. У Warrior і Mage метод ShowInfo() використовує base.ShowInfo(). Дії викликаються для елементів масиву Character[].

## Реалізація

[Lab7_Inheritance.cs](Lab7_Inheritance.cs)

```csharp
Character[] party = { warrior, mage, new Healer("Oksana", 82, 25) };
foreach (Character member in party)
{
    member.ShowInfo();
    member.Action();
}
```

## Запуск і перевірка

У цій папці з .NET 10 SDK виконайте команду.

```powershell
dotnet run --project Lab07.csproj
```

## Результат

Один виклик Action() у циклі виконав різні дії для воїна, мага й цілителя.

[Повний звіт у Word](Report.docx)

[Повний вивід запуску](result.txt)

```text
Bohdan attacks with strength 22.
Yana casts a spell.
Actions through Character references:
Bohdan: 100 HP
Strength: 22
Bohdan attacks with strength 22.
Yana: 65 HP
Mana: 70
Yana casts a spell.
Oksana: 82 HP
```

## Контрольне запитання

**Який метод Action() викликається через Character?**

Перевизначення класу фактичного екземпляра.
