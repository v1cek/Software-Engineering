# Лабораторна робота №12

**Інженерія програмного забезпечення**

Патерн Observer: система подій і підписок у іграх

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Використати подію OnHealthChanged для оновлення здоров’я та відтворення звуку.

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

## Контрольне запитання

**Як Player передає зміни здоров’я підписникам?**

За допомогою події OnHealthChanged з новим значенням HP.
