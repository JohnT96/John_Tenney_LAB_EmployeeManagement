/*
 * Name: John Tenney
 * Date: December 8, 2026
 * Assignment: SDC320L - Project Week 4 - Database Interactions
 * Purpose: Main menu for the Retail Employee Management System.
 * Allows employees to be added, viewed, updated and deleted in SQLite.
 */
using Microsoft.Data.Sqlite;

// CONSTRUCTOR: Opens or creates the persistent employee database.
EmployeeRepository repository = new EmployeeRepository("employees.db");
Console.WriteLine("======================================");
Console.WriteLine("   RETAIL EMPLOYEE MANAGEMENT SYSTEM");
Console.WriteLine("   Project Week 4 - Database Interactions");
Console.WriteLine("           John Tenney");
Console.WriteLine("======================================");
Console.WriteLine("Welcome! Use the numbered menu to manage employee records.");
Console.WriteLine("Changes are saved to employees.db.");

while (true)
{
    Console.WriteLine("\n========== MAIN MENU ==========");
    Console.WriteLine("1. View All Employees");
    Console.WriteLine("2. View Sales Department");
    Console.WriteLine("3. View Warehouse Department");
    Console.WriteLine("4. View Management Department");
    Console.WriteLine("5. View Payroll Summary");
    Console.WriteLine("6. View Constructor Demonstration");
    Console.WriteLine("7. Add Employee");
    Console.WriteLine("8. Find Employee by ID");
    Console.WriteLine("9. Update Employee");
    Console.WriteLine("10. Delete Employee");
    Console.WriteLine("0. Exit");
    Console.Write("Enter your selection: ");
    string? choice = Console.ReadLine();
    if (choice == null || choice == "0")
    {
        Console.WriteLine("Thank you for using the system!");
        break;
    }
    try
    {
        switch (choice)
        {
            case "1":
                Display(repository.GetAll());
                break;
            case "2": case "3": case "4":
                string name = choice == "2" ? "Sales" : choice == "3" ? "Warehouse" : "Management";
                // COMPOSITION: Rebuild departments from current database records.
                Department department = new Department(name);
                foreach (Employee employee in repository.GetAll().Where(e => e.Department == name))
                    department.AddEmployee(employee);
                department.DisplayEmployees();
                break;
            case "5":
                decimal total = 0;
                // ABSTRACTION: IPayable uses each employee's own pay calculation.
                foreach (IPayable payable in repository.GetAll().OfType<IPayable>())
                {
                    Employee employee = (Employee)payable;
                    decimal pay = payable.CalculatePay();
                    Console.WriteLine($"{employee.Name}: {pay:C}");
                    total += pay;
                }
                Console.WriteLine($"Total Payroll: {total:C}");
                break;
            case "6":
                HourlyEmployee example = new HourlyEmployee();
                example.DisplayEmployeeDetails();
                // ACCESS SPECIFIERS: Public methods modify private setters.
                example.UpdateInfo("Emily Brown", "Warehouse", "Inventory Associate");
                example.UpdatePayInfo(18m, 40m);
                example.DisplayEmployeeDetails();
                Employee parameterized = new HourlyEmployee(104, "Emily Brown", "Warehouse", "Inventory Associate", 18m, 40m);
                parameterized.DisplayEmployeeDetails();
                break;
            case "7":
                int addId = ReadId();
                if (repository.GetAll().Any(e => e.EmployeeId == addId))
                    Console.WriteLine("Employee ID already exists.");
                else
                    Console.WriteLine(repository.Add(ReadEmployee(addId)) ? "Employee added to database." : "Employee ID already exists.");
                break;
            case "8":
                int findId = ReadId();
                Display(repository.GetAll().Where(e => e.EmployeeId == findId));
                break;
            case "9":
                int updateId = ReadId();
                Employee? existing = repository.GetAll().FirstOrDefault(e => e.EmployeeId == updateId);
                if (existing == null) { Console.WriteLine("Employee not found."); break; }
                existing.DisplayEmployeeDetails();
                Console.WriteLine("Enter the updated employee information.");
                Console.WriteLine(repository.Update(ReadEmployee(updateId)) ? "Employee updated in database." : "Employee not found.");
                break;
            case "10":
                int deleteId = ReadId();
                Console.Write("Delete this employee? (y/n): ");
                if (Console.ReadLine()?.Trim().ToLower() == "y")
                    Console.WriteLine(repository.Delete(deleteId) ? "Employee deleted from database." : "Employee not found.");
                else Console.WriteLine("Delete canceled.");
                break;
            default:
                Console.WriteLine("Invalid selection. Please try again.");
                break;
        }
    }
    catch (SqliteException ex) { Console.WriteLine("Database error: " + ex.Message); }
    catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    catch (EndOfStreamException) { break; }
}

static void Display(IEnumerable<Employee> employees)
{
    bool found = false;
    foreach (Employee employee in employees)
    {
        found = true;
        employee.DisplayEmployeeDetails();
        Console.WriteLine("------------------------------");
    }
    if (!found) Console.WriteLine("No employees found.");
}

static string ReadText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string value = (Console.ReadLine() ?? throw new EndOfStreamException()).Trim();
        if (value.Length > 0) return value;
        Console.WriteLine("Please enter a value.");
    }
}

static int ReadId()
{
    while (true)
    {
        if (int.TryParse(ReadText("Employee ID: "), out int id) && id > 0) return id;
        Console.WriteLine("Enter a positive whole number.");
    }
}

static decimal ReadNumber(string prompt, decimal max = 1000000000m)
{
    while (true)
    {
        if (decimal.TryParse(ReadText(prompt), out decimal number) && number >= 0 && number <= max) return number;
        Console.WriteLine($"Enter a number between 0 and {max}.");
    }
}

static Employee ReadEmployee(int id)
{
    string name = ReadText("Name: ");
    string department;
    while (true)
    {
        string selection = ReadText("Department (1. Sales, 2. Warehouse, 3. Management): ");
        department = selection switch { "1" => "Sales", "2" => "Warehouse", "3" => "Management", _ => "" };
        if (department != "") break;
        Console.WriteLine("Invalid department.");
    }
    string position = ReadText("Position: ");
    while (true)
    {
        switch (ReadText("Pay type (1. Hourly, 2. Salary, 3. Commission): "))
        {
            case "1": return new HourlyEmployee(id, name, department, position,
                ReadNumber("Hourly rate: "), ReadNumber("Hours worked: "));
            case "2": return new SalariedEmployee(id, name, department, position, ReadNumber("Salary: "));
            case "3": return new CommissionEmployee(id, name, department, position,
                ReadNumber("Base salary: "), ReadNumber("Total sales: "), ReadNumber("Commission percent (0-100): ", 100) / 100);
            default: Console.WriteLine("Invalid pay type."); break;
        }
    }
}
