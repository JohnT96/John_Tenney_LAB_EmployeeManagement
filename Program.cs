
/*
 * Name: John Tenney
 * Date: December 1, 2026
 * File: Program.cs
 * Assignment: SDC320L - Project Week 3
 * Purpose: Main application for the Retail Employee
 * Management System. Demonstrates abstraction,
 * constructors, access specifiers, composition,
 * interfaces, and polymorphism.
 */

using System;
using System.Collections.Generic;

// CONSTRUCTORS: Create departments using
// parameterized constructors.
Department sales = new Department("Sales");
Department warehouse = new Department("Warehouse");
Department management = new Department("Management");

// Create realistic sample employees using
// parameterized constructors.

CommissionEmployee employee1 = new CommissionEmployee(
    101,
    "James Wilson",
    "Sales",
    "Sales Consultant",
    2000m,
    30000m,
    0.05m
);

HourlyEmployee employee2 = new HourlyEmployee(
    102,
    "Sarah Johnson",
    "Warehouse",
    "Warehouse Associate",
    20m,
    40m
);

SalariedEmployee employee3 = new SalariedEmployee(
    103,
    "Michael Davis",
    "Management",
    "Store Manager",
    1250m
);

// CONSTRUCTORS: Demonstrate a default constructor.
// Update the object using public methods instead
// of directly modifying private property setters.

HourlyEmployee employee4 = new HourlyEmployee();

employee4.UpdateInfo(
    "Emily Brown",
    "Warehouse",
    "Inventory Associate"
);

employee4.UpdatePayInfo(18m, 40m);

// COMPOSITION: Add employees to departments.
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

// INTERFACE: Different employee types can be
// stored using the IPayable interface.
List<IPayable> payroll = new List<IPayable>
{
    employee1,
    employee2,
    employee3
};

// Display Week 3 title and welcome message.
Console.WriteLine("======================================");
Console.WriteLine("   RETAIL EMPLOYEE MANAGEMENT SYSTEM");
Console.WriteLine("      SDC320L - Project Week 3");
Console.WriteLine("           John Tenney");
Console.WriteLine("======================================");
Console.WriteLine();
Console.WriteLine("Welcome to the Employee Management System!");
Console.WriteLine("Use the numbered menu to view employees,");
Console.WriteLine("select a department, or view payroll.");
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
    Console.WriteLine("6. View Constructor Demonstration");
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
                    $"{employeeInfo.Name}: {pay:C}"
                );

                totalPayroll += pay;
            }

            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Total Payroll: {totalPayroll:C}");
            Console.WriteLine("=====================================");
            break;

        case "6":
            Console.WriteLine();
            Console.WriteLine("======= CONSTRUCTOR DEMONSTRATION =======");

            Console.WriteLine();
            Console.WriteLine("Parameterized Constructor:");

            // ABSTRACTION: An Employee reference can
            // access a derived class implementation.
            Employee example = employee2;
            example.DisplayEmployeeDetails();

            Console.WriteLine();
            Console.WriteLine("Default Constructor (Before Update):");

            HourlyEmployee defaultEmployee = new HourlyEmployee();
            defaultEmployee.DisplayEmployeeDetails();

            Console.WriteLine();
            Console.WriteLine("Default Constructor (After Update):");

            // ACCESS SPECIFIERS: Public methods update
            // information with private property setters.
            employee4.DisplayEmployeeDetails();

            Console.WriteLine("=========================================");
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
