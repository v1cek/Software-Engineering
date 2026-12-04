# Лабораторна робота №13

**Інженерія програмного забезпечення**

Патерн Strategy: зміна поведінки об’єктів під час виконання

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Змінювати алгоритм атаки персонажа під час виконання.

Player викликає поточну IAttackStrategy. Панель підставляє ближню, дальню, магічну або крижану стратегію. При додаванні FrostAttack логіка Player не змінюється.

## Архітектура

```mermaid
flowchart LR
    N0["Player"]
    N1["IAttackStrategy"]
    N0 --> N1
    N2["Melee / Ranged / Magic / Frost"]
    N1 --> N2
```

## Реалізація

[Lab13Strategy.cs](Assets/Scripts/Lab13Strategy.cs)

```csharp
private void AttackWith(IAttackStrategy strategy)
{
    player.Strategy = strategy;
    Record(player.Attack());
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab13_Strategy](Assets/Scenes/Lab13_Strategy.unity)) та натисніть Play.

Виберіть Melee, Ranged, Magic та Frost і порівняйте повідомлення про шкоду.

## Результат

Меч завдав 18 шкоди, стріла — 12, магічний заряд — 24, а крижана атака — 14 із повідомленням про сповільнення.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game або Console після вибору всіх чотирьох атак](Screenshots/01.png)

*Game або Console після вибору всіх чотирьох атак*

## Контрольне запитання

**Як змінюється атака під час гри?**

Панель передає Player інший об’єкт IAttackStrategy, а Player викликає його Attack().
