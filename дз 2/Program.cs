public class Employee
{
    public string Name { get; set; }
    public decimal BaseSalary { get; set; }

    public Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    public virtual decimal CalculateMonthlySalary()
    {
        return BaseSalary;
    }
}

public class Manager : Employee
{
    public decimal Bonus { get; set; }

    public Manager(string name, decimal baseSalary, decimal bonus)
        : base(name, baseSalary)
    {
        Bonus = bonus;
    }

    public override decimal CalculateMonthlySalary()
    {
        return BaseSalary + Bonus;
    }
}

public class Developer : Employee
{
    public int LinesOfCodeWritten { get; set; }

    public Developer(string name, decimal baseSalary, int linesOfCodeWritten)
        : base(name, baseSalary)
    {
        LinesOfCodeWritten = linesOfCodeWritten;
    }

    public override decimal CalculateMonthlySalary()
    {
        // Премия: 0.5 за каждую строку кода — коэффициент можно поменять под условие
        decimal premium = LinesOfCodeWritten * 0.5m;
        return BaseSalary + premium;
    }
}

public class Program
{
    public static void Main()
    {
        var employees = new List<Employee>
        {
            new Manager("Иван Петров", 100000, 5000),
            new Developer("Анна Сидорова", 90000, 10500),
            new Manager("Олег Васильев", 120000, 10000)
        };

        Console.WriteLine("--- Расчет заработной платы ---");
        foreach (var emp in employees)
        {
            string role = emp is Manager ? "Менеджер" : "Разработчик";
            Console.WriteLine($"Зарплата для {role} {emp.Name}: {emp.CalculateMonthlySalary()}");
        }
    }
}