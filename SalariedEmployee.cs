
/*
 * Name: John Tenney
 * Date: December 1, 2026
 * File: SalariedEmployee.cs
 * Assignment: SDC320L - Project Week 3
 * Purpose: Defines employees who receive a fixed salary.
 */

public class SalariedEmployee : Employee, IPayable
{
    // ACCESS SPECIFIERS: Private setter protects salary data.
    public decimal Salary { get; private set; }

    // Default constructor.
    public SalariedEmployee() : base()
    {
        Salary = 0m;
    }

    // Parameterized constructor initializes employee information.
    public SalariedEmployee(int employeeId, string name,
        string department, string position, decimal salary)
        : base(employeeId, name, department, position)
    {
        Salary = salary;
    }

    // Public method allows salary to be updated.
    public void UpdatePayInfo(decimal salary)
    {
        Salary = salary;
    }

    // ABSTRACTION: Implements the abstract base class method.
    // POLYMORPHISM: Returns the employee's fixed salary.
    public override decimal CalculatePay()
    {
        return Salary;
    }

    // Overrides the abstract employee display method.
    public override void DisplayEmployeeDetails()
    {
        DisplayInfo();

        Console.WriteLine($"Salary: {Salary:C}");
        Console.WriteLine($"Total Pay: {CalculatePay():C}");
    }
}
