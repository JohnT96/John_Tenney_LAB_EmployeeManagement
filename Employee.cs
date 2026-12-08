
/*
 * Name: John Tenney
 * Date: December 8, 2026
 * File: Employee.cs
 * Assignment: SDC320L - Project Week 4
 * Purpose: Abstract base class that stores information
 * shared by all employee types.
 */

// ABSTRACTION: Employee is an abstract class.
// Only derived employee types can be instantiated.
public abstract class Employee
{
    // ACCESS SPECIFIERS: Information can be read publicly,
    // but only modified within this class.
    public int EmployeeId { get; private set; }
    public string Name { get; private set; }
    public string Department { get; private set; }
    public string Position { get; private set; }

    // Default constructor.
    // Protected allows derived classes to use it.
    protected Employee()
    {
        EmployeeId = 0;
        Name = "Unknown";
        Department = "Unassigned";
        Position = "Unassigned";
    }

    // Parameterized constructor.
    protected Employee(int employeeId, string name,
        string department, string position)
    {
        EmployeeId = employeeId;
        Name = name;
        Department = department;
        Position = position;
    }

    // Public method allows employee information to be updated.
    public void UpdateInfo(string name, string department,
        string position)
    {
        Name = name;
        Department = department;
        Position = position;
    }

    // Abstract methods must be implemented by derived classes.
    public abstract decimal CalculatePay();

    public abstract void DisplayEmployeeDetails();

    // Protected because only derived classes need this method.
    protected void DisplayInfo()
    {
        Console.WriteLine($"Employee ID: {EmployeeId}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Position: {Position}");
    }
}
