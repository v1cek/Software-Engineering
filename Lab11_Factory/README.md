# Лабораторна робота №11

**Інженерія програмного забезпечення**

Патерн Factory Method: створення об’єктів без прив’язки до конкретних класів

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Відокремити створення ворогів від елементів керування.

EnemyCreator задає CreateEnemy(string), EnemySpawner створює Prefab за конфігурацією. Список містить Goblin, Troll та Wisp. Новий тип додається як запис із назвою та Prefab.

## Архітектура

```mermaid
flowchart LR
    N0["Spawn buttons"]
    N1["EnemyCreator.CreateEnemy"]
    N0 --> N1
    N2["EnemySpawner"]
    N1 --> N2
    N3["Goblin / Troll / Wisp prefabs"]
    N2 --> N3
```

## Реалізація

[Lab11Factory.cs](Assets/Scripts/Lab11Factory.cs)

```csharp
public override GameObject CreateEnemy(string type)
{
    if (!prefabs.TryGetValue(type, out GameObject prefab))
        throw new ArgumentException($"Unknown enemy: {type}", nameof(type));

    return UnityEngine.Object.Instantiate(prefab);
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab11_Factory](Assets/Scenes/Lab11_Factory.unity)) та натисніть Play.

Натисніть Spawn Goblin, Spawn Troll і Spawn Wisp та перевірте створені об’єкти в Hierarchy.

## Результат

Фабрика створила Goblin #1, Troll #2 та Wisp #3. Усі три об’єкти видно в Game та Hierarchy.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game та Hierarchy після створення Goblin, Troll і Wisp](Screenshots/01.png)

*Game та Hierarchy після створення Goblin, Troll і Wisp*

## Контрольне запитання

**Як додати четвертий тип ворога?**

Додати запис із назвою та префабом до конфігурації EnemySpawner.
