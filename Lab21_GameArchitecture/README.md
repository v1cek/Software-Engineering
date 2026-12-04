# Лабораторна робота №21

**Інженерія програмного забезпечення**

Комбінація патернів: побудова архітектури ігрової системи

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Поєднати Singleton, Observer, Factory, State, Command і Facade в одній сцені.

GameFacade використовує EnemySpawner для створення ворогів і CommandInvoker для руху гравця. GameManager публікує повідомлення для панелі. Ворог вибирає стан Patrol або Attack за відстанню до гравця.

## Архітектура

```mermaid
flowchart LR
    N0["Game UI"]
    N1["GameFacade"]
    N0 --> N1
    N2["EnemySpawner"]
    N1 --> N2
    N3["Enemy"]
    N2 --> N3
    N4["Patrol / Attack"]
    N3 --> N4
    N5["CommandInvoker"]
    N1 --> N5
    N6["GameManager"]
    N1 --> N6
    N6 --> N0
```

## Реалізація

[Lab21GameManager.cs](Assets/Scripts/Lab21GameManager.cs) · [Lab21Architecture.cs](Assets/Scripts/Lab21Architecture.cs) · [Lab11Factory.cs](Assets/Scripts/Lab11Factory.cs) · [Lab15Command.cs](Assets/Scripts/Lab15Command.cs)

```csharp
public void UndoLastAction()
{
    if (!commands.Undo())
    {
        manager.Publish("Undo history is empty");
        return;
    }

    manager.Publish($"Undo restored X = {player.position.x:F1}");
    UpdateStates();
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab21_GameArchitecture](Assets/Scenes/Lab21_GameArchitecture.unity)) та натисніть Play.

Натисніть Spawn enemy, Move player right та Undo last action. Перевірте переходи Patrol → Attack → Patrol.

## Результат

Фабрика створила трьох Goblin. Перший Goblin перейшов з Patrol до Attack після руху гравця до X = 1. Undo відновив X = 0, а Goblin повернувся в Patrol.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game, Console та Hierarchy після Spawn enemy, Move player right і Undo last action](Screenshots/01.png)

*Game, Console та Hierarchy після Spawn enemy, Move player right і Undo last action*

## Контрольне запитання

**Як Undo впливає на стан ворога?**

Відновлює позицію гравця, після чого фасад повторно перевіряє відстань і стан ворога.
