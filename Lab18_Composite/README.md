# Лабораторна робота №18

**Інженерія програмного забезпечення**

Патерн Composite: створення ієрархічних структур об’єктів

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Побудувати вкладену ієрархію об’єктів через Composite.

World Group містить Building і Forest Group. Forest Group містить Tree та Enemy. Group реалізує той самий виклик Render(), що й листові класи, і поширює його на дочірні елементи.

## Архітектура

```mermaid
flowchart LR
    N0["World Group"]
    N1["Building"]
    N0 --> N1
    N2["Forest Group"]
    N0 --> N2
    N3["Tree"]
    N2 --> N3
    N4["Enemy"]
    N2 --> N4
```

## Реалізація

[Lab18Composite.cs](Assets/Scripts/Lab18Composite.cs)

```csharp
internal sealed class Group : IGameComponent
{
    private readonly List<IGameComponent> children = new();

    public void Add(IGameComponent component) => children.Add(component);

    public void Render()
    {
        foreach (IGameComponent child in children)
            child.Render();
    }
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab18_Composite](Assets/Scenes/Lab18_Composite.unity)) та натисніть Play.

У Hierarchy розгорніть World Group і Forest Group, натисніть Render world та звірте повідомлення в Console.

## Результат

У Hierarchy розгорнуто World Group і вкладену Forest Group, що містить Tree та Enemy. Журнал підтвердив виклики Render для Building, Tree та Enemy.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Журнал Render та об’єкти сцени](Screenshots/01.png)

*Журнал Render та об’єкти сцени*

![Розгорнута Hierarchy з World Group, Forest Group та дочірніми об’єктами](Screenshots/02.png)

*Розгорнута Hierarchy з World Group, Forest Group та дочірніми об’єктами*

## Контрольне запитання

**Як обробляється вкладена група?**

Group викликає Render() кожного дочірнього елемента. Вкладена група повторює цей обхід.
