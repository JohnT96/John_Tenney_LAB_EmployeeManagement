
/*
 * Name: John Tenney
 * Date: November 15, 2026
 * File: SalariedEmployee.cs
 * Purpose: Defines a salaried employee who inherits
 * from the Employee base class.
 */

// INHERITANCE: SalariedEmployee inherits from Employee.
public class SalariedEmployee : Employee
{
    public decimal AnnualSalary { get; set; }

    public decimal CalculateMonthlyPay()
    {
        return AnnualSalary / 12;
    }

    public void DisplaySalaryInfo()
    {
        DisplayInfo();

        Console.WriteLine($"Annual Salary: {AnnualSalary:C}");
        Console.WriteLine($"Monthly Pay: {CalculateMonthlyPay():C}");
    }
}
