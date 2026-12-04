# Лабораторна робота №18

**Інженерія програмного забезпечення**

Патерн Composite: створення ієрархічних структур об’єктів

Віктор Малигін · Кіб12340д

## Мета роботи

Побудувати вкладену ієрархію об’єктів через Composite.

## Середовище розробки

Unity Editor 6000.6.12f1, C#. Платформа Windows.

## Теоретичні відомості

Composite представляє листові елементи й групи спільним інтерфейсом. Група передає операцію всім дочірнім елементам.

## Структура проєкту

- [Lab18Composite.cs](Assets/Scripts/Lab18Composite.cs)
- [Сцени Unity](Assets/Scenes)
- [Звіт у Word](Report.docx)

## Хід роботи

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

## Самостійна робота

Перевірено вкладені групи ігрових об’єктів. Окреме дерево UI з Show та приховуванням гілок ще не додано.

## Контрольні запитання

**1. У чому полягає суть патерну Composite?**

Окремі елементи й групи підтримують один контракт, а група передає операцію дочірнім елементам.

**2. Які класи виконують ролі Leaf і Composite?**

Листи — Building, Tree та Enemy. Композит — Group. Усі реалізують IGameComponent.

**3. Як реалізується рекурсивна обробка вкладених елементів?**

Group перебирає дітей і викликає Render(). Якщо дитина теж Group, вона обходить власний список.

**4. Які приклади Composite можна знайти у Unity?**

Дерево Transform, вкладені елементи UI та групи об’єктів сцени.

**5. Які переваги та недоліки має цей патерн у великих системах?**

Клієнт працює з окремим елементом і деревом через один метод. Спільний інтерфейс може приховати спеціальні операції, а великі дерева потребують контролю глибини й циклів.

## Висновки

У Hierarchy розгорнуто World Group і вкладену Forest Group, що містить Tree та Enemy. Журнал підтвердив виклики Render для Building, Tree та Enemy.
