
/*
 * Name: John Tenney
 * Date: November 22, 2026
 * File: Program.cs
 * Assignment: SDC320L - Project Week 2
 * Purpose: Main application for the Retail Employee
 * Management System. Demonstrates inheritance,
 * composition, interfaces, and polymorphism.
 */

using System;
using System.Collections.Generic;

// Create departments to demonstrate composition.
Department sales = new Department
{
    DepartmentName = "Sales"
};

Department warehouse = new Department
{
    DepartmentName = "Warehouse"
};

Department management = new Department
{
    DepartmentName = "Management"
};

// Create sample employees.
// INHERITANCE: Each employee type inherits from Employee.

CommissionEmployee employee1 = new CommissionEmployee
{
    EmployeeId = 101,
    Name = "James Wilson",
    Department = "Sales",
    Position = "Sales Consultant",
    BaseSalary = 2000m,
    TotalSales = 30000m,
    CommissionRate = 0.05m
};

HourlyEmployee employee2 = new HourlyEmployee
{
    EmployeeId = 102,
    Name = "Sarah Johnson",
    Department = "Warehouse",
    Position = "Warehouse Associate",
    HourlyRate = 20m,
    HoursWorked = 40
};

SalariedEmployee employee3 = new SalariedEmployee
{
    EmployeeId = 103,
    Name = "Michael Davis",
    Department = "Management",
    Position = "Store Manager",
    AnnualSalary = 65000m
};

// COMPOSITION: Add employees to their departments.
sales.AddEmployee(employee1);
warehouse.AddEmployee(employee2);
management.AddEmployee(employee3);

// Store departments in a list.
List<Department> departments = new List<Department>
{
    sales,
    warehouse,
    management
};

// INTERFACE: Store different employee types as IPayable.
// POLYMORPHISM: Each object has its own CalculatePay() method.
List<IPayable> payroll = new List<IPayable>
{
    employee1,
    employee2,
    employee3
};

// Display Week 2 title and welcome message.
Console.WriteLine("======================================");
Console.WriteLine("   RETAIL EMPLOYEE MANAGEMENT SYSTEM");
Console.WriteLine("      SDC320L - Project Week 2");
Console.WriteLine("           John Tenney");
Console.WriteLine("======================================");
Console.WriteLine();
Console.WriteLine("Welcome to the Employee Management System!");
Console.WriteLine("Use the numbered menu to view employees,");
Console.WriteLine("select a department, or view the payroll.");
Console.WriteLine();

// Main application menu.
bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("========== MAIN MENU ==========");
    Console.WriteLine("1. View All Employees");
    Console.WriteLine("2. View Sales Department");
    Console.WriteLine("3. View Warehouse Department");
    Console.WriteLine("4. View Management Department");
    Console.WriteLine("5. View Payroll Summary");
    Console.WriteLine("0. Exit");
    Console.WriteLine("================================");
    Console.Write("Enter your selection: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            foreach (Department department in departments)
            {
                department.DisplayEmployees();
            }
            break;

        case "2":
            sales.DisplayEmployees();
            break;

        case "3":
            warehouse.DisplayEmployees();
            break;

        case "4":
            management.DisplayEmployees();
            break;

        case "5":
            Console.WriteLine();
            Console.WriteLine("========== PAYROLL SUMMARY ==========");

            decimal totalPayroll = 0m;

            // POLYMORPHISM: Each employee uses its own
            // implementation of CalculatePay().
            foreach (IPayable employee in payroll)
            {
                Employee employeeInfo = (Employee)employee;

                decimal pay = employee.CalculatePay();

                Console.WriteLine(
                    $"{employeeInfo.Name} ({employeeInfo.Department}): {pay:C}"
                );

                totalPayroll += pay;
            }

            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Total Payroll: {totalPayroll:C}");
            Console.WriteLine("=====================================");
            break;

        case "0":
            Console.WriteLine("Thank you for using the system!");
            running = false;
            break;

        default:
            Console.WriteLine("Invalid selection. Please try again.");
            break;
    }
}
