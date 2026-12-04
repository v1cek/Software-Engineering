# Лабораторна робота №2

**Інженерія програмного забезпечення**

Основи мови C#: типи даних, змінні та оператори

Віктор Малигін · Кіб12340д

## Мета роботи

Дослідити базові типи C# та арифметичні, логічні й рядкові операції.

## Середовище розробки

Unity Editor 6000.6.12f1, C#. Платформа Windows.

## Теоретичні відомості

Тип значення визначає набір допустимих операцій. int зберігає цілі числа, float — дробові, bool — логічні значення, string — текст. SerializeField дозволяє редагувати приватне поле в Inspector.

## Структура проєкту

- [DataTypes.cs](Assets/Scripts/DataTypes.cs)
- [Сцени Unity](Assets/Scenes)
- [Звіт у Word](Report.docx)

## Хід роботи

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

У двох зафіксованих запусках `Health: 100` дало `Is alive: True`, `Health: 0` — `Is alive: False`. В обох випадках `Enemy Orc deals 25 damage`. Також перевірено суму 25, різницю 15 та добуток 100.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Inspector з DataTypes і Console з початковими значеннями](Screenshots/01.png)

*Inspector з DataTypes і Console з початковими значеннями*

![Console після зміни Health на 0](Screenshots/02.png)

*Console після зміни Health на 0*

## Самостійна робота

`EnemyStats` зберігає ім’я, силу атаки, здоров’я та швидкість і розраховує шкоду. `DataTypes` передає дані з Inspector і зберігає формат виводу з наведених кадрів.

[EnemyStats.cs](Assets/Scripts/EnemyStats.cs).

## Контрольні запитання

**1. Що таке змінна і як вона створюється у C#?**

Змінна має ім’я, тип і значення. У C# її можна оголосити так: int health = 100.

**2. У чому різниця між типами int і float?**

int зберігає цілі числа, float — числа одинарної точності з дробовою частиною. У літералах float використовують суфікс f.

**3. Для чого потрібні логічні оператори?**

Оператори &&, || і ! поєднують або заперечують логічні умови. Вираз health > 0 дає bool через оператор порівняння.

**4. Як у Unity можна побачити значення змінних під час виконання програми?**

Значення серіалізованих полів видно в Inspector. Довільні значення можна вивести через Debug.Log або перевірити у відлагоджувачі.

**5. Чим відрізняється public від private?**

До public можна звертатися з іншого коду, якщо доступний тип. private обмежує доступ межами класу. Атрибут SerializeField окремо відкриває приватне поле для серіалізації Unity.

## Висновки

У двох зафіксованих запусках `Health: 100` дало `Is alive: True`, `Health: 0` — `Is alive: False`. В обох випадках `Enemy Orc deals 25 damage`. Також перевірено суму 25, різницю 15 та добуток 100.
