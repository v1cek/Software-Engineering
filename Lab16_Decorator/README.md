# Лабораторна робота №16

**Інженерія програмного забезпечення**

Патерн Decorator: розширення функціональності без зміни вихідного коду

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Розширити ефекти зброї через декоратори.

FireWeapon та IceWeapon обгортають IWeapon, додаючи ефект і шкоду. Під час старту послідовно демонструються базова зброя, вогонь та поєднання вогню з льодом.

## Архітектура

```mermaid
flowchart LR
    N0["IceWeapon"]
    N1["FireWeapon"]
    N0 --> N1
    N2["BasicWeapon"]
    N1 --> N2
```

## Реалізація

[Lab16Decorator.cs](Assets/Scripts/Lab16Decorator.cs)

```csharp
internal sealed class FireWeapon : IWeapon
{
    private readonly IWeapon weapon;
    public FireWeapon(IWeapon weapon) => this.weapon = weapon;
    public int Damage => weapon.Damage + 5;
    public string Hit() => weapon.Hit() + " + burn";
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab16_Decorator](Assets/Scenes/Lab16_Decorator.unity)) та натисніть Play.

Порівняйте три початкові результати в Console. Спробуйте Add fire, Add ice та Reset to base weapon.

## Результат

Базова зброя завдала 10 шкоди, з вогнем — 15, з вогнем і льодом — 18. Повторне додавання ефектів дало 23 і 26, а скидання повернуло шкоду до 10. Повторні обгортки накопичують ефекти, що потрібно враховувати в балансі гри.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game або Console з трьома початковими результатами](Screenshots/01.png)

*Game або Console з трьома початковими результатами*

## Контрольне запитання

**Як декоратори впливають на шкоду?**

Кожен додає свій ефект і бонус до результату внутрішнього IWeapon.
