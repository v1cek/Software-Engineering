# Лабораторна робота №9

**Інженерія програмного забезпечення**

Шаблони проєктування: введення у патерни, приклади з ігор

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Розібрати класифікацію патернів і перевірити Singleton та Observer.

Singleton належить до породжувальних патернів, Adapter — до структурних, Observer — до поведінкових. Два класи змінюють рахунок через GameManager.Instance. EventManager сповіщає HUD і журнал про підбір предмета. Для порівняння DirectPickup викликає обидва класи безпосередньо.

## Архітектура

```mermaid
flowchart LR
    N0["CoinPickup"]
    N1["GameManager.Instance"]
    N0 --> N1
    N2["EventManager"]
    N0 --> N2
    N3["InventoryHud"]
    N2 --> N3
    N4["PickupLog"]
    N2 --> N4
```

## Реалізація

[Lab9_Patterns.cs](Lab9_Patterns.cs) · [PickupDemo.cs](Patterns/PickupDemo.cs)

```csharp
public void Publish(string item)
{
    foreach (ISubscriber subscriber in subscribers.ToArray())
        subscriber.UpdateUI(item);
}
```

## Запуск і перевірка

У цій папці з .NET 10 SDK виконайте команду.

```powershell
dotnet run --project Lab09.csproj
```

## Результат

У перевіреному запуску рахунок дорівнював 15. Після відписки HUD повідомлення Potion отримав лише журнал. Для додавання нового отримувача EventManager достатньо підписки.

[Повний звіт у Word](Report.docx)

[Повний вивід запуску](result.txt)

```text
HUD: picked up Coin
Log: Coin
Score read through another caller: 15
Log: Potion
Direct calls require changing the pickup when a recipient is added:
HUD: picked up Key
Log: Key
```

## Контрольне запитання

**Як додати новий отримувач подій?**

Підписати його на EventManager через спільний інтерфейс.
