# Лабораторна робота №15

**Інженерія програмного забезпечення**

Патерн Command: реалізація команд, історії дій та відміни операцій

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Реалізувати рух як об’єкти-команди з історією, скасуванням і повторенням.

MoveCommand запам’ятовує позицію перед виконанням. CommandInvoker переносить команди між стеками Undo та Redo. Після нової дії старий стек Redo очищується.

## Архітектура

```mermaid
flowchart LR
    N0["Game UI"]
    N1["CommandInvoker"]
    N0 --> N1
    N2["MoveCommand"]
    N1 --> N2
    N3["Player Transform"]
    N2 --> N3
    N4["Undo and Redo stacks"]
    N1 --> N4
```

## Реалізація

[Lab15Command.cs](Assets/Scripts/Lab15Command.cs)

```csharp
public bool Undo()
{
    if (history.Count == 0)
        return false;

    ICommand command = history.Pop();
    command.Undo();
    redo.Push(command);
    return true;
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab15_Command](Assets/Scenes/Lab15_Command.unity)) та натисніть Play.

Натисніть двічі Move right, потім Undo, Redo і Clear history. Простежте координату X та розмір історії.

## Результат

Два рухи праворуч змінили X з 0 до 2. Undo повернув X до 1, Redo — до 2. Clear history обнулив лічильник історії, а позиція залишилася X = 2.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game і Console після двох Move right, Undo, Redo і Clear history](Screenshots/01.png)

*Game і Console після двох Move right, Undo, Redo і Clear history*

## Контрольне запитання

**Що Undo відновлює в MoveCommand?**

Координати, які команда зберегла перед переміщенням.
