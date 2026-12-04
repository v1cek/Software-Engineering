# Лабораторна робота №21

**Інженерія програмного забезпечення**

Комбінація патернів: побудова архітектури ігрової системи

Віктор Малигін · Кіб12340д

## Мета роботи

Поєднати Singleton, Observer, Factory, State, Command і Facade в одній сцені.

## Середовище розробки

Unity Editor 6000.6.12f1, C#. Платформа Windows.

## Теоретичні відомості

Архітектура поєднує патерни за відповідальністю: фабрика створює, події сповіщають, стани керують поведінкою, команди зберігають історію, фасад координує.

## Структура проєкту

- [Lab21GameManager.cs](Assets/Scripts/Lab21GameManager.cs)
- [Lab21Architecture.cs](Assets/Scripts/Lab21Architecture.cs)
- [Lab11Factory.cs](Assets/Scripts/Lab11Factory.cs)
- [Lab15Command.cs](Assets/Scripts/Lab15Command.cs)
- [Сцени Unity](Assets/Scenes)
- [Звіт у Word](Report.docx)

## Хід роботи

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

## Самостійна робота

Мінігра поєднує Factory, State, Observer, Command, Singleton та Facade. Фабрика створює ворогів, State визначає їхню реакцію на гравця, а Observer передає зміни до інтерфейсу гри. На кадрі показано рух, Undo і переходи між Patrol та Attack.

## Контрольні запитання

**1. Чому важливо комбінувати патерни, а не використовувати їх окремо?**

Різні патерни відповідають за різні частини: створення, повідомлення, стани й історію дій. Комбінація дозволяє зв’язати їх через чіткі контракти.

**2. Які з розглянутих шаблонів найчастіше зустрічаються у Unity-проєктах?**

Поширені приклади — Observer для ігрових подій, State для персонажів, Factory для створення за префабами та Command для керування й історії.

**3. Як забезпечити слабку зв’язність між компонентами в архітектурі гри?**

Залежати від невеликих інтерфейсів, передавати залежності й використовувати події там, де видавець не має знати підписників.

**4. Як використання Facade допомагає уникнути надмірної складності у великому проєкті?**

GameFacade зводить запуск, створення ворога та скасування дії до методів, які викликає UI. Деталі взаємодії залишаються в підсистемах.

**5. Які принципи SOLID підтримують модульну архітектуру, побудовану на патернах?**

SRP розділяє ролі, OCP дозволяє додавати реалізації, LSP вимагає взаємозамінності, ISP пропонує вузькі контракти, а DIP — залежність від абстракцій.

## Висновки

Фабрика створила трьох Goblin. Перший Goblin перейшов з Patrol до Attack після руху гравця до X = 1. Undo відновив X = 0, а Goblin повернувся в Patrol.
