
/*
 * Name: John Tenney
 * Date: December 8, 2026
 * File: HourlyEmployee.cs
 * Assignment: SDC320L - Project Week 4
 * Purpose: Defines an employee who gets paid
 * based on their hourly rate and hours worked.
 */

public class HourlyEmployee : Employee, IPayable
{
    // ACCESS SPECIFIERS: Private setters protect pay information.
    public decimal HourlyRate { get; private set; }
    public decimal HoursWorked { get; private set; }

    // Default constructor.
    public HourlyEmployee() : base()
    {
        HourlyRate = 0m;
        HoursWorked = 0m;
    }

    // Parameterized constructor calls the base class constructor.
    public HourlyEmployee(int employeeId, string name,
        string department, string position,
        decimal hourlyRate, decimal hoursWorked)
        : base(employeeId, name, department, position)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    // Public method allows hourly pay information to be updated.
    public void UpdatePayInfo(decimal hourlyRate, decimal hoursWorked)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    // ABSTRACTION: Implements the abstract CalculatePay method.
    // POLYMORPHISM: Calculates pay based on hours worked.
    public override decimal CalculatePay()
    {
        return HourlyRate * HoursWorked;
    }

    // Overrides the abstract method from the Employee class.
    public override void DisplayEmployeeDetails()
    {
        DisplayInfo();

        Console.WriteLine($"Hourly Rate: {HourlyRate:C}");
        Console.WriteLine($"Hours Worked: {HoursWorked}");
        Console.WriteLine($"Total Pay: {CalculatePay():C}");
    }
}
