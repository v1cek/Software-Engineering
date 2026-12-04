# Лабораторна робота №20

**Інженерія програмного забезпечення**

Патерн Prototype: клонування об’єктів у програмних системах

Віктор Малигін · Кіб12340д

## Мета роботи

Перевірити клонування даних у C# і об’єктів Unity.

## Середовище розробки

Unity Editor 6000.6.12f1, C#. Платформа Windows.

## Теоретичні відомості

Prototype копіює вже налаштований об’єкт. Для змінюваних колекцій потрібна окрема копія даних; Unity Instantiate() створює новий об’єкт рушія.

## Структура проєкту

- [Lab20Prototype.cs](Assets/Scripts/Lab20Prototype.cs)
- [Сцени Unity](Assets/Scenes)
- [Звіт у Word](Report.docx)

## Хід роботи

EnemyPrototype.Clone() створює нову модель, а Instantiate() — візуальну копію Prefab. Для копій змінюються назва, здоров’я, висота й колір.

## Архітектура

```mermaid
flowchart LR
    N0["EnemyPrototype"]
    N1["Clone: name and HP"]
    N0 --> N1
    N2["Sentinel prefab"]
    N3["Instantiate"]
    N2 --> N3
    N4["Six customized GameObjects"]
    N3 --> N4
```

## Реалізація

[Lab20Prototype.cs](Assets/Scripts/Lab20Prototype.cs)

```csharp
internal sealed class EnemyPrototype
{
    public string Name { get; set; }
    public int Health { get; set; }

    public EnemyPrototype(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public EnemyPrototype Clone() => new EnemyPrototype(Name, Health);
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab20_Prototype](Assets/Scenes/Lab20_Prototype.unity)) та натисніть Play.

Натисніть Clone and customize кілька разів. Порівняйте моделі та їхні HP з оригіналом. Для самостійної вправи натисніть Compare artifact clones і звірте кількість ефектів та Power у журналі.

## Результат

Створено шість клонів різного кольору та розміру. Їхнє здоров’я становить від 70 до 20 HP, а оригінал зберіг 80 HP.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Game і Hierarchy з оригіналом і кількома клонами](Screenshots/01.png)

*Game і Hierarchy з оригіналом і кількома клонами*

## Самостійна робота

Кнопка Compare artifact clones копіює меч, щит і зілля. Clone() створює окремий список ефектів для кожної копії. Instantiate() копіює ScriptableObject, після чого можна незалежно змінити його Power. Попередній кадр підтверджує сцену із шістьма клонами Sentinel. Нову кнопку перевірено компіляцією.

[Клонування артефактів](Assets/Scripts/ArtifactPrototype.cs)

## Контрольні запитання

**1. У чому полягає ідея патерну Prototype?**

Нові об’єкти створюють копіюванням налаштованого прототипу.

**2. Яку проблему він вирішує?**

Зменшує повторну ініціалізацію однакових базових даних, залишаючи можливість змінювати копії.

**3. Як він реалізується у C# без Unity?**

Можна реалізувати Clone(), використати конструктор копіювання або MemberwiseClone() з окремим копіюванням змінюваних вкладених даних. У цій роботі Clone() створює нову модель з ім’ям і HP.

**4. Які приклади використання цього патерну є у Unity?**

Instantiate() створює копії префабів, GameObject або ScriptableObject.

**5. Які обмеження має підхід клонування об’єктів?**

Поверхнева копія може ділити змінювані посилання з оригіналом. Глибоке копіювання потребує явних правил для вкладених об’єктів і зовнішніх ресурсів.

## Висновки

Створено шість клонів різного кольору та розміру. Їхнє здоров’я становить від 70 до 20 HP, а оригінал зберіг 80 HP.
