# Лабораторна робота №10

**Інженерія програмного забезпечення**

Патерн Singleton: контроль єдиного екземпляра в системі

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Перевірити доступ до спільних GameManager та AudioManager і збереження стану між завантаженнями сцени.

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

## Контрольне запитання

**Як перевірити, що екземпляр пережив перезавантаження?**

Зіставити ідентифікатор менеджера і значення рахунку до та після Reload scene.
