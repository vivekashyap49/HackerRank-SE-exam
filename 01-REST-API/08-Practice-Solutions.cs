using System;
using System.Collections.Generic;
using System.Text.Json;

class Employee
{
    public string name { get; set; } = "";
    public int salary { get; set; }
    public string department { get; set; } = "";
}

class ApiResponse
{
    public int total_pages { get; set; }
    public List<Employee> data { get; set; } = new List<Employee>();
}

class Program
{
    static string FetchPage(int page)
    {
        if (page == 1)
            return @"{""total_pages"":2,""data"":[
            {""name"":""Amit"",""salary"":40000,""department"":""IT""},
            {""name"":""Rahul"",""salary"":60000,""department"":""IT""},
            {""name"":""Neha"",""salary"":70000,""department"":""HR""}]}";
        if (page == 2)
            return @"{""total_pages"":2,""data"":[
            {""name"":""Vivek"",""salary"":60000,""department"":""IT""},
            {""name"":""Zoya"",""salary"":30000,""department"":""HR""},
            {""name"":""Anu"",""salary"":60000,""department"":""IT""}]}";
        throw new ArgumentOutOfRangeException(nameof(page));
    }

    static List<Employee> GetAll(Func<int, string> fetchPage)
    {
        List<Employee> employees = new List<Employee>();
        int totalPages = 1;
        for (int page = 1; page <= totalPages; page++)
        {
            ApiResponse result = JsonSerializer.Deserialize<ApiResponse>(fetchPage(page));
            if (result == null)
                throw new InvalidOperationException("Invalid response");
            totalPages = result.total_pages;
            employees.AddRange(result.data);
        }
        return employees;
    }

    // Q1
    static int CountEmployees(List<Employee> employees, int threshold)
    {
        int count = 0;
        foreach (Employee emp in employees)
            if (emp.salary >= threshold)
                count++;
        return count;
    }

    // Q2
    static long TotalSalary(List<Employee> employees, string dept)
    {
        long total = 0;
        foreach (Employee emp in employees)
            if (emp.department == dept)
                total += emp.salary;
        return total;
    }

    // Q3
    static string HighestPaid(List<Employee> employees, string dept)
    {
        Employee best = null;
        foreach (Employee emp in employees)
        {
            if (emp.department != dept)
                continue;
            if (best == null || emp.salary > best.salary ||
                (emp.salary == best.salary &&
                 string.CompareOrdinal(emp.name, best.name) < 0))
                best = emp;
        }
        return best == null ? "" : best.name;
    }

    // Q4
    static List<string> SortedNames(List<Employee> employees, int threshold)
    {
        List<string> names = new List<string>();
        foreach (Employee emp in employees)
            if (emp.salary >= threshold)
                names.Add(emp.name);
        names.Sort(StringComparer.Ordinal);
        return names;
    }

    // Q5
    static long AverageSalary(List<Employee> employees, string dept)
    {
        long total = 0;
        int count = 0;
        foreach (Employee emp in employees)
        {
            if (emp.department == dept)
            {
                total += emp.salary;
                count++;
            }
        }
        return count == 0 ? 0 : total / count;
    }

    static void Check(bool ok, string name)
    {
        if (!ok)
            throw new Exception("Failed: " + name);
        Console.WriteLine("PASS: " + name);
    }

    static void Main()
    {
        List<Employee> employees = GetAll(FetchPage);
        Check(CountEmployees(employees, 60000) == 4, "count across pages");
        Check(CountEmployees(employees, 80000) == 0, "no match");
        Check(TotalSalary(employees, "IT") == 220000, "sum");
        Check(TotalSalary(employees, "Sales") == 0, "empty sum");
        Check(HighestPaid(employees, "IT") == "Anu", "tie");
        Check(HighestPaid(employees, "HR") == "Neha", "highest");
        Check(HighestPaid(employees, "Sales") == "", "no employee");
        Check(string.Join(",", SortedNames(employees, 60000)) == "Anu,Neha,Rahul,Vivek", "sorted");
        Check(AverageSalary(employees, "IT") == 55000, "average");
        Check(AverageSalary(employees, "HR") == 50000, "average HR");
        Check(AverageSalary(employees, "Sales") == 0, "empty average");
        List<Employee> large = new List<Employee> {
            new Employee { name = "A", department = "IT", salary = 2000000000 },
            new Employee { name = "B", department = "IT", salary = 2000000000 }
        };
        Check(TotalSalary(large, "IT") == 4000000000L, "overflow");
        Check(GetAll(p => @"{""total_pages"":1,""data"":[]}").Count == 0, "empty page");
    }
}
// All 13 assertions should pass. These are local self-tests, not official hidden tests.
// GetAll uses O(N) memory for teaching; streaming aggregation can use O(1).
