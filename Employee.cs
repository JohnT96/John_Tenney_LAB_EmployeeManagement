
/*
 * Name: John Tenney
 * Date: November 15, 2026
 * File: Employee.cs
 * Purpose: Defines the base Employee class used to
 * store information shared by all employee types.
 */

public class Employee
{
    public int EmployeeId { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public string Position { get; set; } = "";

    // Base class for demonstrating inheritance.
    // Hourly, salaried, and commission employees
    // will inherit these properties.

    public void DisplayInfo()
    {
        Console.WriteLine($"Employee ID: {EmployeeId}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Position: {Position}");
    }
}
