# Лабораторна робота №6

**Інженерія програмного забезпечення**

Класи та об’єкти в C#: основи об’єктно-орієнтованого підходу

Віктор Малигін · Кіб12340д

## Мета та хід роботи

Створити об’єкти класу, перевірити конструктор, інкапсуляцію та властивості.

Student ініціалізує приватні поля через конструктор і відкриває доступ через властивості. Три екземпляри збережено в масиві. Окремий клас Rectangle обчислює площу.

## Реалізація

[Lab6_Classes.cs](Lab6_Classes.cs)

```csharp
sealed class Student
{
    private string name;
    private int age;
    private double grade;

    public string Name { get => name; set => name = value; }
    public int Age { get => age; set => age = value; }
    public double Grade { get => grade; set => grade = value; }

    public Student(string name, int age, double grade)
    {
        this.name = name;
        this.age = age;
        this.grade = grade;
    }
```

## Запуск і перевірка

У цій папці з .NET 10 SDK виконайте команду.

```powershell
dotnet run --project Lab06.csproj
```

## Результат

Під час перевірки оцінку першого студента змінено з 88 на 92. Для прямокутників обчислено площі 12 та 12,5.

[Повний звіт у Word](Report.docx)

[Повний вивід запуску](result.txt)

```text
Before update: Olena, grade 88
Name: Olena, Age: 18, Grade: 92
Name: Ihor, Age: 19, Grade: 91
Name: Mariia, Age: 18, Grade: 95
Rectangle area: 12
Rectangle area: 12,5
```

## Контрольне запитання

**Для чого потрібен конструктор Student?**

Він задає початкові значення імені, віку й оцінки.
