# Лабораторна робота №12

**Інженерія програмного забезпечення**

Патерн Observer: система подій і підписок у іграх

Віктор Малигін · Кіб12340д

## Мета роботи

Використати подію OnHealthChanged для оновлення здоров’я та відтворення звуку.

## Середовище розробки

Unity Editor 6000.6.12f1, C#. Платформа Windows.

## Теоретичні відомості

Observer дозволяє одному видавцю повідомляти кількох підписників. У C# типізована подія визначає дані, які отримають обробники.

## Структура проєкту

- [Lab12Player.cs](Assets/Scripts/Lab12Player.cs)
- [Lab12Observer.cs](Assets/Scripts/Lab12Observer.cs)
- [Lab12AudioObserver.cs](Assets/Scripts/Lab12AudioObserver.cs)
- [Сцени Unity](Assets/Scenes)
- [Звіт у Word](Report.docx)

## Хід роботи

Player публікує нове значення при зміні HP. HealthUI та AudioManager мають окремі підписки, які знімаються під час вимкнення. Кнопка Compare dispatch вимірює тривалість 100 000 прямих і подієвих викликів.

## Архітектура

```mermaid
flowchart LR
    N0["Player"]
    N1["OnHealthChanged"]
    N0 --> N1
    N2["HealthUI"]
    N1 --> N2
    N3["AudioManager"]
    N1 --> N3
```

## Реалізація

[Lab12Player.cs](Assets/Scripts/Lab12Player.cs) · [Lab12Observer.cs](Assets/Scripts/Lab12Observer.cs) · [Lab12AudioObserver.cs](Assets/Scripts/Lab12AudioObserver.cs)

```csharp
public void Damage(int amount)
{
    int remaining = Mathf.Max(0, Health - amount);
    if (remaining == Health)
        return;

    Health = remaining;
    OnHealthChanged?.Invoke(Health);
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab12_Observer](Assets/Scenes/Lab12_Observer.unity)) та натисніть Play.

Двічі натисніть Take 15 damage, потім Compare direct and event dispatch. Перевірте HP, події та час викликів у Console.

## Результат

Після двох ударів здоров’я знизилося зі 100 до 70 HP. HealthUI та AudioManager отримали обидві події. У цьому запуску 100 000 прямих викликів зайняли 1859 тактів Stopwatch, через подію — 3184 такти.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Реакції HealthUI та AudioManager і замір тривалості викликів](Screenshots/01.png)

*Реакції HealthUI та AudioManager і замір тривалості викликів*

## Самостійна робота

У Unity перевірено OnHealthChanged з UI та звуком. Окрема подія OnItemCollected з UI, звуком і статистикою ще не реалізована.

## Контрольні запитання

**1. У чому полягає суть патерну Observer?**

Видавець повідомляє підписників про зміну через подію.

**2. Які ролі виконують видавець і підписники?**

Player публікує OnHealthChanged, а HealthUI та AudioManager реагують кожен по-своєму.

**3. Які переваги дає використання подій у Unity замість прямих викликів?**

Видавець не мусить знати конкретні компоненти, а підписників можна додавати незалежно. Ціна — складніше простежити, хто реагує на подію.

**4. Як реалізується відписка від подій і чому це важливо?**

Обробник видаляють оператором -=, у роботі в OnDisable(). Це припиняє виклики до вимкненого компонента.

**5. Наведи приклади застосування Observer у типових ігрових системах.**

Оновлення шкали здоров’я, звук при отриманні шкоди, підбір предметів та система досягнень.

## Висновки

Після двох ударів здоров’я знизилося зі 100 до 70 HP. HealthUI та AudioManager отримали обидві події. У цьому запуску 100 000 прямих викликів зайняли 1859 тактів Stopwatch, через подію — 3184 такти.
