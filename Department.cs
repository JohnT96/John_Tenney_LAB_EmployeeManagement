
/*
 * Name: John Tenney
 * Date: November 15, 2026
 * File: Department.cs
 * Purpose: Defines a department that contains
 * and manages a collection of employees.
 */

using System;
using System.Collections.Generic;

public class Department
{
    public string DepartmentName { get; set; } = "";

    // COMPOSITION: Department contains Employee objects.
    private List<Employee> employees = new List<Employee>();

    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
    }

    public void DisplayEmployees()
    {
        Console.WriteLine();
        Console.WriteLine($"Department: {DepartmentName}");
        Console.WriteLine("------------------------------");

        if (employees.Count == 0)
        {
            Console.WriteLine("No employees in this department.");
            return;
        }

        foreach (Employee employee in employees)
        {
            // Check the employee type to display
            // the appropriate pay information.

            if (employee is HourlyEmployee hourly)
            {
                hourly.DisplayHourlyInfo();
            }
            else if (employee is SalariedEmployee salaried)
            {
                salaried.DisplaySalaryInfo();
            }
            else if (employee is CommissionEmployee commission)
            {
                commission.DisplayCommissionInfo();
            }
            else
            {
                employee.DisplayInfo();
            }

            Console.WriteLine("------------------------------");
        }
    }
}
