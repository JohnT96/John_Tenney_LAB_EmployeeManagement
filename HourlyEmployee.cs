
/*
 * Name: John Tenney
 * Date: November 22, 2026
 * File: HourlyEmployee.cs
 * Assignment: SDC320L - Project Week 2
 * Purpose: Defines an employee who gets paid
 * based on their hourly rate and hours worked.
 */

// INHERITANCE: HourlyEmployee inherits from Employee.
// INTERFACE: HourlyEmployee implements IPayable.
public class HourlyEmployee : Employee, IPayable
{
    public decimal HourlyRate { get; set; }
    public decimal HoursWorked { get; set; }

    public decimal CalculateTotalPay()
    {
        return HourlyRate * HoursWorked;
    }

    // POLYMORPHISM: Hourly employees calculate pay
    // differently than commission employees.
    public decimal CalculatePay()
    {
        return CalculateTotalPay();
    }

    public void DisplayHourlyInfo()
    {
        DisplayInfo();

        Console.WriteLine($"Hourly Rate: {HourlyRate:C}");
        Console.WriteLine($"Hours Worked: {HoursWorked}");
        Console.WriteLine($"Total Pay: {CalculatePay():C}");
    }
}
