
/*
 * Name: John Tenney
 * Date: November 15, 2026
 * File: HourlyEmployee.cs
 * Purpose: Defines an hourly employee who inherits
 * from the Employee base class.
 */

// INHERITANCE: HourlyEmployee inherits from Employee.
public class HourlyEmployee : Employee
{
    public decimal HourlyRate { get; set; }
    public double HoursWorked { get; set; }

    public decimal CalculatePay()
    {
        return HourlyRate * (decimal)HoursWorked;
    }

    public void DisplayHourlyInfo()
    {
        DisplayInfo();

        Console.WriteLine($"Hourly Rate: {HourlyRate:C}");
        Console.WriteLine($"Hours Worked: {HoursWorked}");
        Console.WriteLine($"Total Pay: {CalculatePay():C}");
    }
}
