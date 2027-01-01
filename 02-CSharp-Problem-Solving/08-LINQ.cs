using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public string Name { get; set; }
    public string Department { get; set; }
    public int Salary { get; set; }
}

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 5, 2, 8, 1, 6, 3 };

        List<int> evenNumbers = numbers
            .Where(n => n % 2 == 0)
            .ToList();

        List<int> sortedNumbers = numbers
            .OrderBy(n => n)
            .ToList();

        List<int> doubledNumbers = numbers
            .Select(n => n * 2)
            .ToList();

        Console.WriteLine(string.Join(" ", evenNumbers));
        Console.WriteLine(string.Join(" ", sortedNumbers));
        Console.WriteLine(string.Join(" ", doubledNumbers));

        List<Employee> employees = new List<Employee>
        {
            new Employee { Name = "Amit", Department = "IT", Salary = 40000 },
            new Employee { Name = "Neha", Department = "HR", Salary = 50000 },
            new Employee { Name = "Rahul", Department = "IT", Salary = 60000 }
        };

        List<Employee> highSalary = employees
            .Where(e => e.Salary >= 50000)
            .OrderBy(e => e.Name)
            .ToList();

        foreach (Employee emp in highSalary)
        {
            Console.WriteLine(emp.Name + " " + emp.Salary);
        }

        var departmentCount = employees
            .GroupBy(e => e.Department)
            .Select(g => new { Department = g.Key, Count = g.Count() });

        foreach (var item in departmentCount)
        {
            Console.WriteLine(item.Department + " " + item.Count);
        }
    }
}

// Where: filters records.
// Select: transforms each record.
// OrderBy: sorts ascending.
// GroupBy: groups records by a key.
// ToList: executes the query and creates a List.
