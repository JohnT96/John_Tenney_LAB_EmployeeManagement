
/*
 * Name: John Tenney
 * Date: December 8, 2026
 * File: Department.cs
 * Assignment: SDC320L - Project Week 4
 * Purpose: Defines a department that contains
 * and manages a collection of employees.
 */

using System;
using System.Collections.Generic;

public class Department
{
    // ACCESS SPECIFIERS: Private setter protects the department name.
    public string DepartmentName { get; private set; }

    // COMPOSITION: Department contains Employee objects.
    // Private prevents outside access to the employee collection.
    private List<Employee> employees = new List<Employee>();

    // Default constructor.
    public Department()
    {
        DepartmentName = "Unassigned";
    }

    // Parameterized constructor.
    public Department(string departmentName)
    {
        DepartmentName = departmentName;
    }

    // Public method allows employees to be added.
    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
    }

    public void RemoveEmployee(Employee employee)
    {
        employees.Remove(employee);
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
            // ABSTRACTION AND POLYMORPHISM:
            // Each employee uses its own implementation
            // of the abstract display method.
            employee.DisplayEmployeeDetails();

            Console.WriteLine("------------------------------");
        }
    }
}
