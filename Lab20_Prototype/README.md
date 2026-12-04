# Лабораторна робота №20

**Інженерія програмного забезпечення**

Патерн Prototype: клонування об’єктів у програмних системах

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Перевірити клонування даних у C# і об’єктів Unity.

EnemyPrototype.Clone() створює нову модель, а Instantiate() — візуальну копію Prefab. Для копій змінюються назва, здоров’я, висота й колір.

## Архітектура

```mermaid
flowchart LR
    N0["EnemyPrototype"]
    N1["Clone: name and HP"]
    N0 --> N1
    N2["Sentinel prefab"]
    N3["Instantiate"]
    N2 --> N3
    N4["Six customized GameObjects"]
    N3 --> N4
```

## Реалізація

[Lab20Prototype.cs](Assets/Scripts/Lab20Prototype.cs)

```csharp
internal sealed class EnemyPrototype
{
    public string Name { get; set; }
    public int Health { get; set; }

    public EnemyPrototype(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public EnemyPrototype Clone() => new EnemyPrototype(Name, Health);
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab20_Prototype](Assets/Scenes/Lab20_Prototype.unity)) та натисніть Play.

Натисніть Clone and customize кілька разів. Порівняйте моделі та їхні HP з оригіналом.

## Результат

Створено шість клонів різного кольору та розміру. Їхнє здоров’я становить від 70 до 20 HP, а оригінал зберіг 80 HP.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game і Hierarchy з оригіналом і кількома клонами](Screenshots/01.png)

*Game і Hierarchy з оригіналом і кількома клонами*

## Контрольне запитання

**Що в цій роботі копіюють Clone та Instantiate?**

Clone копіює ім’я та HP моделі C#. Instantiate створює новий GameObject із префаба.
