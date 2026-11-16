
/*
 * Name: John Tenney
 * Date: November 15, 2026
 * File: CommissionEmployee.cs
 * Purpose: Defines an employee who receives a base
 * salary plus commission based on sales.
 */

// INHERITANCE: CommissionEmployee inherits from Employee.
public class CommissionEmployee : Employee
{
    public decimal BaseSalary { get; set; }
    public decimal TotalSales { get; set; }
    public decimal CommissionRate { get; set; }

    public decimal CalculateCommission()
    {
        return TotalSales * CommissionRate;
    }

    public decimal CalculateTotalPay()
    {
        return BaseSalary + CalculateCommission();
    }

    public void DisplayCommissionInfo()
    {
        DisplayInfo();

        Console.WriteLine($"Base Salary: {BaseSalary:C}");
        Console.WriteLine($"Total Sales: {TotalSales:C}");
        Console.WriteLine($"Commission Rate: {CommissionRate:P}");
        Console.WriteLine($"Commission Earned: {CalculateCommission():C}");
        Console.WriteLine($"Total Pay: {CalculateTotalPay():C}");
    }
}
