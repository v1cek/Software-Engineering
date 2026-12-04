Student[] students =
{
    new Student("Olena", 18, 88),
    new Student("Ihor", 19, 91),
    new Student("Mariia", 18, 95)
};

Console.WriteLine($"Before update: {students[0].Name}, grade {students[0].Grade}");
students[0].Grade = 92;
foreach (Student student in students)
    student.ShowInfo();

foreach (Rectangle rectangle in new[] { new Rectangle(3, 4), new Rectangle(5, 2.5) })
    Console.WriteLine($"Rectangle area: {rectangle.CalculateArea()}");

ClassesPractice.Run();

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

    public void ShowInfo() => Console.WriteLine($"Name: {Name}, Age: {Age}, Grade: {Grade}");
}

sealed class Rectangle(double width, double height)
{
    public double CalculateArea() => width * height;
}
