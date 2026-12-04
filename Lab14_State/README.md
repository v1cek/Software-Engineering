# Лабораторна робота №14

**Інженерія програмного забезпечення**

Патерн State: зміна станів об’єкта під час виконання програми

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Описати поведінку персонажа через стани Idle, Run та Jump.

Player делегує дії поточному IState. Change() викликає Exit попереднього стану, а потім Enter нового. Після завершення стрибка персонаж переходить в Idle.

## Архітектура

```mermaid
flowchart LR
    N0["Idle"]
    N1["Run"]
    N0 --> N1
    N2["Jump"]
    N1 --> N2
    N2 --> N0
```

## Реалізація

[Lab14State.cs](Assets/Scripts/Lab14State.cs)

```csharp
public void Change(IState next)
{
    if (currentState != null)
    {
        currentState.Exit(body);
        log($"Exit {currentState.Name}");
    }

    currentState = next;
    age = 0;
    currentState.Enter(body);
    log($"Enter {currentState.Name}");
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab14_State](Assets/Scenes/Lab14_State.unity)) та натисніть Play.

Натисніть Run, потім Jump і дочекайтеся переходу в Idle.

## Результат

Журнал підтвердив переходи Run → Jump → Idle. При переходах Exit попереднього стану з’являвся перед Enter наступного.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game після Run, а потім Jump, з історією переходів](Screenshots/01.png)

*Game після Run, а потім Jump, з історією переходів*

## Контрольне запитання

**У якому порядку викликаються Exit та Enter?**

Спочатку Exit поточного стану, потім Enter нового.
