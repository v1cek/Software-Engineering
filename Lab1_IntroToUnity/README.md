# Лабораторна робота №1

**Інженерія програмного забезпечення**

Встановлення Unity, C# та середовищ розробки Rider : Visual Studio. Огляд інструментів

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Ознайомитися з Unity Editor, IDE та підключенням компонентів C#.

У сцені Intro куб має компонент HelloWorld. У MyFirstScene додано куб, сферу та площину, а RotateObject оновлює кут повороту куба щокадру.

## Реалізація

[HelloWorld.cs](Assets/Scripts/HelloWorld.cs) · [RotateObject.cs](Assets/Scripts/RotateObject.cs)

```csharp
private void Start()
{
    Debug.Log("Hello Unity World!");
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Intro](Assets/Scenes/Intro.unity), [MyFirstScene](Assets/Scenes/MyFirstScene.unity)) та натисніть Play.

Запустіть Intro для повідомлення в Console. У MyFirstScene куб обертається, а Console повідомляє про запуск скрипту.

## Результат

Unity Editor 6000.6.12f1 відкрив проєкт. У сцені Intro консоль показала Hello Unity World!, а після запуску MyFirstScene — повідомлення про обертання куба.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Версія встановленого Unity Editor у заголовку вікна](Screenshots/01.png)

*Версія встановленого Unity Editor у заголовку вікна*

![Скрипт HelloWorld.cs у Visual Studio](Screenshots/02.png)

*Скрипт HelloWorld.cs у Visual Studio*

![Сцена Intro з кубом і повідомленням Hello Unity World!](Screenshots/03.png)

*Сцена Intro з кубом і повідомленням Hello Unity World!*

![Сцена MyFirstScene з кубом, сферою, площиною та повідомленням Console](Screenshots/04.png)

*Сцена MyFirstScene з кубом, сферою, площиною та повідомленням Console*

## Контрольне запитання

**Коли викликається Start()?**

Один раз перед першим Update() для активного компонента.
