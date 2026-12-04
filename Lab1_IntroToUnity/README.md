# Лабораторна робота №1

**Інженерія програмного забезпечення**

Встановлення Unity, C# та середовищ розробки Rider : Visual Studio. Огляд інструментів

Віктор Малигін · Кіб12340д

## Мета роботи

Ознайомитися з Unity Editor, IDE та підключенням компонентів C#.

## Середовище розробки

Unity Editor 6000.6.12f1, C#. Платформа Windows.

## Теоретичні відомості

GameObject є контейнером компонентів. Transform зберігає положення, обертання і масштаб. Unity викликає Start() під час запуску активного компонента та Update() щокадру.

## Структура проєкту

- [HelloWorld.cs](Assets/Scripts/HelloWorld.cs)
- [RotateObject.cs](Assets/Scripts/RotateObject.cs)
- [Сцени Unity](Assets/Scenes)
- [Звіт у Word](Report.docx)

## Хід роботи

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

У Console зафіксовано `Hello Unity World!` і `MyFirstScene: the cube is rotating.`. У заголовку вікна підтверджено версію Unity. Кадру самого процесу встановлення в комплекті немає.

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

## Самостійна робота

Сцена `MyFirstScene` містить Cube, Sphere та Plane. Скрипт `RotateObject` обертає куб, а результат показано на другому кадрі запуску.

## Контрольні запитання

**1. Для чого потрібен Unity Hub і які його функції?**

Unity Hub встановлює версії редактора та модулі, відкриває і створює проєкти й керує ліцензією.

**2. Яка роль мови C# у проєкті Unity?**

C# задає поведінку об’єктів. У цій роботі Start() виводить повідомлення, а Update() обертає куб.

**3. Чим відрізняються компоненти GameObject від скриптів?**

Компонент — екземпляр поведінки або даних на GameObject, наприклад Transform. Скрипт — файл із кодом. Клас MonoBehaviour з цього файлу можна додати як компонент.

**4. Які основні вікна присутні в Unity Editor і що вони відображають?**

Scene редагує сцену, Game показує результат камери, Hierarchy містить дерево об’єктів, Project показує файли, Inspector — властивості й компоненти, Console — повідомлення.

**5. Які переваги має JetBrains Rider у порівнянні з Visual Studio?**

Rider має глибокий аналіз C# і навігацію між кодом та об’єктами Unity. Обидві IDE підтримують налагодження, а у звіті використано Visual Studio.

## Висновки

У Console зафіксовано `Hello Unity World!` і `MyFirstScene: the cube is rotating.`. У заголовку вікна підтверджено версію Unity.
