# Лабораторна робота №10

**Інженерія програмного забезпечення**

Патерн Singleton: контроль єдиного екземпляра в системі

Віктор Малигін · Кіб12340д

## Мета роботи

Перевірити доступ до спільних GameManager та AudioManager і збереження стану між завантаженнями сцени.

## Середовище розробки

Unity Editor 6000.6.12f1, C#. Платформа Windows.

## Теоретичні відомості

Singleton надає доступ до одного екземпляра. У Unity життєвий цикл компонента вимагає контролю дублікатів у Awake() і збереження потрібного об’єкта між сценами.

## Структура проєкту

- [Lab10GameManager.cs](Assets/Scripts/Lab10GameManager.cs)
- [Lab10AudioManager.cs](Assets/Scripts/Lab10AudioManager.cs)
- [Lab10Singleton.cs](Assets/Scripts/Lab10Singleton.cs)
- [Сцени Unity](Assets/Scenes)
- [Звіт у Word](Report.docx)

## Хід роботи

GameManager і AudioManager перевіряють Instance у Awake(), видаляють дублікати та застосовують DontDestroyOnLoad. Панель змінює рахунок і перезавантажує сцену. AudioManager циклічно відтворює згенерований звук.

## Архітектура

```mermaid
flowchart LR
    N0["Score UI"]
    N1["GameManager.Instance"]
    N0 --> N1
    N2["Reload scene"]
    N2 --> N1
    N3["AudioManager.Instance"]
    N2 --> N3
```

## Реалізація

[Lab10GameManager.cs](Assets/Scripts/Lab10GameManager.cs) · [Lab10AudioManager.cs](Assets/Scripts/Lab10AudioManager.cs) · [Lab10Singleton.cs](Assets/Scripts/Lab10Singleton.cs)

```csharp
private void Awake()
{
    if (Instance != null && Instance != this)
    {
        Destroy(gameObject);
        return;
    }

    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```

## Запуск і перевірка

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab10_Singleton](Assets/Scenes/Lab10_Singleton.unity)) та натисніть Play.

Натисніть Add 10 points, потім Reload scene. Порівняйте рахунок та ідентифікатори менеджерів у Console.

## Результат

Після Add 10 points рахунок змінився з 0 до 10. Після Reload scene він залишився 10. Ідентифікатори GameManager 13311:2816 та AudioManager 13357:1792 збіглися до й після перезавантаження.

[Повний звіт у Word](Report.docx)

## Скриншоти

![Рахунок та ID перед перезавантаженням](Screenshots/01.png)

*Рахунок та ID перед перезавантаженням*

![Рахунок та ID після перезавантаження](Screenshots/02.png)

*Рахунок та ID після перезавантаження*

## Самостійна робота

У проєкті перевірено збереження GameManager та AudioManager між завантаженнями сцени. Окремий SettingsManager для налаштувань звуку й графіки через PlayerPrefs ще не додано.

## Контрольні запитання

**1. Для чого використовується патерн Singleton?**

Для контролю єдиного екземпляра та спільного доступу до нього.

**2. Як реалізується контроль створення єдиного екземпляра класу?**

У звичайному C# використовують закритий конструктор і статичну властивість. У цій сцені Awake() закріплює Instance або видаляє дублікат.

**3. У яких випадках Singleton може бути шкідливим для архітектури?**

Глобальний стан приховує залежності та ускладнює ізольовані тести. Надмірне використання посилює зв’язність.

**4. Як реалізація Singleton у Unity відрізняється від класичного прикладу в C#?**

MonoBehaviour створює Unity як компонент, тому перевірка відбувається в Awake(). Звичайний клас може сам контролювати конструктор.

**5. Як забезпечити, щоб Singleton не дублювався між сценами?**

Поточний екземпляр зберігається через DontDestroyOnLoad, а новий екземпляр у наступній сцені видаляється під час Awake().

## Висновки

Після Add 10 points рахунок змінився з 0 до 10. Після Reload scene він залишився 10. Ідентифікатори GameManager 13311:2816 та AudioManager 13357:1792 збіглися до й після перезавантаження.
