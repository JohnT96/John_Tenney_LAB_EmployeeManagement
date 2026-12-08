
/*
 * Name: John Tenney
 * Date: December 8, 2026
 * File: CommissionEmployee.cs
 * Assignment: SDC320L - Project Week 4
 * Purpose: Defines employees who receive a base
 * salary plus commission based on sales.
 */

public class CommissionEmployee : Employee, IPayable
{
    // ACCESS SPECIFIERS: Private setters protect payroll data.
    public decimal BaseSalary { get; private set; }
    public decimal TotalSales { get; private set; }
    public decimal CommissionRate { get; private set; }

    // Default constructor calls the base class constructor.
    public CommissionEmployee() : base()
    {
        BaseSalary = 0m;
        TotalSales = 0m;
        CommissionRate = 0m;
    }

    // Parameterized constructor initializes employee information.
    public CommissionEmployee(int employeeId, string name,
        string department, string position, decimal baseSalary,
        decimal totalSales, decimal commissionRate)
        : base(employeeId, name, department, position)
    {
        BaseSalary = baseSalary;
        TotalSales = totalSales;
        CommissionRate = commissionRate;
    }

    // Private because this calculation is only used in this class.
    private decimal CalculateCommission()
    {
        return TotalSales * CommissionRate;
    }

    // Public method allows payroll information to be updated.
    public void UpdatePayInfo(decimal baseSalary,
        decimal totalSales, decimal commissionRate)
    {
        BaseSalary = baseSalary;
        TotalSales = totalSales;
        CommissionRate = commissionRate;
    }

    // ABSTRACTION: Overrides the abstract base class method.
    // Also satisfies the IPayable interface.
    public override decimal CalculatePay()
    {
        return BaseSalary + CalculateCommission();
    }

    // POLYMORPHISM: Displays information specific to
    // commission-based employees.
    public override void DisplayEmployeeDetails()
    {
        DisplayInfo();

        Console.WriteLine($"Base Salary: {BaseSalary:C}");
        Console.WriteLine($"Total Sales: {TotalSales:C}");
        Console.WriteLine($"Commission Rate: {CommissionRate:P}");
        Console.WriteLine($"Commission Earned: {CalculateCommission():C}");
        Console.WriteLine($"Total Pay: {CalculatePay():C}");
    }
}
