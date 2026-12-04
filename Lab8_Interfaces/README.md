# Лабораторна робота №8

**Інженерія програмного забезпечення**

Інтерфейси та абстрактні класи в C#: узагальнення поведінки об’єктів

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Перевірити спільні контракти через інтерфейси та абстрактні класи.

Player, Enemy і Boss обробляють шкоду через IDamageable. Sword і Bow успадковують Weapon та визначають власні атаки. Character реалізує два інтерфейси.

## Реалізація

[Lab8_Interfaces.cs](Lab8_Interfaces.cs)

```csharp
abstract class Weapon(string name)
{
    public void ShowInfo() => Console.WriteLine($"Weapon: {name}");
    public abstract void Attack();
}
```

## Запуск і перевірка

У цій папці з .NET 10 SDK виконайте команду.

```powershell
dotnet run --project Lab08.csproj
```

## Результат

Під час запуску однакова шкода спричинила різні повідомлення для трьох об’єктів. Єдиний виклик Attack() дав різний результат для меча й лука.

[Повний звіт у Word](Report.docx)

[Повний вивід запуску](result.txt)

```text
Player lost 15 HP. Remaining: 85.
Enemy took 15 damage!
Boss took 15 damage. Boss enraged!
Weapon: Sword
Swing sword!
Weapon: Bow
Shoot arrow!
Character steps forward.
Character attacks.
```

## Контрольне запитання

**Навіщо використовувати IDamageable?**

За спільним контрактом однаковий виклик TakeDamage() обробляють різні типи.
