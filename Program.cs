
/*
 * Name: John Tenney
 * Date: November 15, 2026
 * File: Program.cs
 * Purpose: Main application for the Week 1
 * Retail Employee Management System.
 * Demonstrates user interaction, inheritance,
 * and composition.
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

// Create realistic sample employees.
// INHERITANCE: Each employee type derives from Employee.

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

// Display welcome message.
Console.WriteLine("======================================");
Console.WriteLine("   RETAIL EMPLOYEE MANAGEMENT SYSTEM");
Console.WriteLine("      SDC320L - Project Week 1");
Console.WriteLine("           John Tenney");
Console.WriteLine("======================================");
Console.WriteLine();
Console.WriteLine("Welcome to the Employee Management System!");
Console.WriteLine("Use the numbered menu to view employee");
Console.WriteLine("information or select a department.");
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

        case "0":
            Console.WriteLine("Thank you for using the system!");
            running = false;
            break;

        default:
            Console.WriteLine("Invalid selection. Please try again.");
            break;
    }
}

