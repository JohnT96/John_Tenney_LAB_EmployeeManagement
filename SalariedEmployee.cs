
/*
 * Name: John Tenney
 * Date: November 22, 2026
 * File: SalariedEmployee.cs
 * Assignment: SDC320L - Project Week 2
 * Purpose: Defines an employee who receives
 * a fixed annual salary.
 */

// INHERITANCE: SalariedEmployee inherits from Employee.
// INTERFACE: SalariedEmployee implements IPayable.
public class SalariedEmployee : Employee, IPayable
{
    public decimal AnnualSalary { get; set; }

    public decimal CalculateMonthlyPay()
    {
        return AnnualSalary / 12;
    }

    // POLYMORPHISM: Salaried employees calculate pay
    // differently than hourly and commission employees.
    public decimal CalculatePay()
    {
        return CalculateMonthlyPay();
    }

    public void DisplaySalaryInfo()
    {
        DisplayInfo();

        Console.WriteLine($"Annual Salary: {AnnualSalary:C}");
        Console.WriteLine($"Monthly Pay: {CalculatePay():C}");
    }
}
