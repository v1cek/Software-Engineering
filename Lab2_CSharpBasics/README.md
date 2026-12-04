# Лабораторна робота №2

**Інженерія програмного забезпечення**

Основи мови C#: типи даних, змінні та оператори

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Дослідити базові типи C# та арифметичні, логічні й рядкові операції.

DataTypes зберігає здоров’я, швидкість, ім’я ворога й стан щита. Start() обчислює суму, різницю та добуток і виводить стан персонажа.

## Реалізація

[DataTypes.cs](Assets/Scripts/DataTypes.cs)

```csharp
private void Start()
{
    int damage = baseDamage + bonusDamage;
    Debug.Log($"Health: {health}, speed: {speed}, enemy: {enemyName}, shield: {hasShield}");
    Debug.Log($"Sum: {damage}; difference: {baseDamage - bonusDamage}; product: {baseDamage * bonusDamage}");
    Debug.Log($"Is alive: {health > 0}");
    Debug.Log("Enemy " + enemyName + " deals " + damage + " damage");
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab02_CSharpBasics](Assets/Scenes/Lab02_CSharpBasics.unity)) та натисніть Play.

Виберіть DataTypes у Hierarchy. У Play перевірте Console. Вийдіть із Play, задайте Health = 0 в Inspector і запустіть сцену знову.

## Результат

Поля доступні в Inspector. Після зміни Health зі 100 на 0 і повторного запуску вираз health > 0 має повернути False.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Inspector з DataTypes і Console з початковими значеннями](Screenshots/01.png)

*Inspector з DataTypes і Console з початковими значеннями*

![Console після зміни Health на 0](Screenshots/02.png)

*Console після зміни Health на 0*

## Контрольне запитання

**Що повертає вираз health > 0?**

Значення bool. Для Health = 100 це True, а для Health = 0 — False.
