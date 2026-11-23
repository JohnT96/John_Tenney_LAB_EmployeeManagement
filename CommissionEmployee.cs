
/*
 * Name: John Tenney
 * Date: November 22, 2026
 * File: CommissionEmployee.cs
 * Assignment: SDC320L - Project Week 2
 * Purpose: Defines an employee who receives a base
 * salary plus commission based on sales.
 */

// INHERITANCE: CommissionEmployee inherits from Employee.
// INTERFACE: CommissionEmployee implements IPayable.
public class CommissionEmployee : Employee, IPayable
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

    // POLYMORPHISM: Each employee type uses its own
    // version of CalculatePay() through IPayable.
    public decimal CalculatePay()
    {
        return CalculateTotalPay();
    }

    public void DisplayCommissionInfo()
    {
        DisplayInfo();

        Console.WriteLine($"Base Salary: {BaseSalary:C}");
        Console.WriteLine($"Total Sales: {TotalSales:C}");
        Console.WriteLine($"Commission Rate: {CommissionRate:P}");
        Console.WriteLine($"Commission Earned: {CalculateCommission():C}");
        Console.WriteLine($"Total Pay: {CalculatePay():C}");
    }
}
