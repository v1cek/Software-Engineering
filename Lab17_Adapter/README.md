# Лабораторна робота №17

**Інженерія програмного забезпечення**

Патерн Adapter: забезпечення сумісності між різними системами

Віктор Малигін · Кіб12340д

## Мета роботи

Узгодити старий формат вводу з поточним інтерфейсом керування.

## Середовище розробки

Unity Editor 6000.6.12f1, C#. Платформа Windows.

## Теоретичні відомості

Adapter перекладає виклики очікуваного інтерфейсу у формат, який підтримує наявний компонент.

## Структура проєкту

- [Lab17Adapter.cs](Assets/Scripts/Lab17Adapter.cs)
- [Сцени Unity](Assets/Scenes)
- [Звіт у Word](Report.docx)

## Хід роботи

LegacyInputAdapter перетворює коди 10 і 20 з OldInputSystem на вектори руху через IInputController. Новий контролер виконує той самий контракт напряму.

## Архітектура

```mermaid
flowchart LR
    N0["PlayerMovement"]
    N1["IInputController"]
    N0 --> N1
    N2["NewInputController"]
    N1 --> N2
    N3["LegacyInputAdapter"]
    N1 --> N3
    N4["OldInputSystem"]
    N3 --> N4
```

## Реалізація

[Lab17Adapter.cs](Assets/Scripts/Lab17Adapter.cs)

```csharp
internal sealed class LegacyInputAdapter : IInputController
{
    private readonly OldInputSystem legacy = new();
    public Vector3 GetOffset(bool right)
    {
        int code = legacy.GetMovementCode(right ? "RIGHT" : "LEFT");
        switch (code)
        {
            case 10: return Vector3.left;
            case 20: return Vector3.right;
            default: return Vector3.zero;
        }
    }
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab17_Adapter](Assets/Scenes/Lab17_Adapter.unity)) та натисніть Play.

Виконайте рухи з Use legacy input, потім повторіть їх з Use new input та порівняйте журнал.

## Результат

І старий ввід через адаптер, і новий контролер перемістили гравця з X = 0 до X = −1 і назад однаковими кнопками.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game після руху з Legacy through adapter та New controller](Screenshots/01.png)

*Game після руху з Legacy through adapter та New controller*

## Самостійна робота

Показано адаптацію умовних кодів старого вводу до IInputController. Інтеграції Input System та FMOD до цієї демонстрації ще не додано.

## Контрольні запитання

**1. У чому полягає суть патерну Adapter?**

Adapter узгоджує несумісний інтерфейс з контрактом, який очікує клієнт.

**2. Які основні елементи містить його структура?**

Клієнт PlayerMovement, цільовий IInputController, старий OldInputSystem та LegacyInputAdapter між ними.

**3. У яких випадках він корисний у реальних ігрових проєктах?**

Під час переходу на нове керування, підключення зовнішнього SDK або заміни сховища з іншим API.

**4. Чим Adapter відрізняється від Decorator і Facade?**

Adapter перетворює інтерфейс, Decorator додає поведінку зі збереженням контракту, Facade надає просту точку входу до підсистем.

**5. Як адаптери допомагають інтегрувати сторонні системи в Unity?**

Обгортка транслює виклики й формати стороннього API в локальні типи, тож ігрова логіка працює з власним контрактом.

## Висновки

І старий ввід через адаптер, і новий контролер перемістили гравця з X = 0 до X = −1 і назад однаковими кнопками.
