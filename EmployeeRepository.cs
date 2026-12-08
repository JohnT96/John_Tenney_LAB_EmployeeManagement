/*
 * Name: John Tenney
 * Date: December 8, 2026
 * Assignment: SDC320L - Project Week 4
 * Purpose: Store and manage employee records in SQLite.
 */
using Microsoft.Data.Sqlite;

public class EmployeeRepository
{
    // ACCESS SPECIFIERS: Only this class manages the connection.
    private readonly string connectionString;

    // CONSTRUCTOR: Initialize the database and seed it only once.
    public EmployeeRepository(string databasePath)
    {
        connectionString = new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "PRAGMA user_version";
        long version = (long)command.ExecuteScalar()!;
        command.CommandText = @"CREATE TABLE IF NOT EXISTS Employees (
            EmployeeId INTEGER PRIMARY KEY,
            Name TEXT NOT NULL, Department TEXT NOT NULL, Position TEXT NOT NULL,
            PayType TEXT NOT NULL, Rate TEXT NOT NULL, Quantity TEXT NOT NULL,
            CommissionRate TEXT NOT NULL)";
        command.ExecuteNonQuery();
        if (version == 0)
        {
            command.CommandText = @"INSERT INTO Employees VALUES
                (101, 'James Wilson', 'Sales', 'Sales Consultant', 'Commission', '2000', '30000', '0.05'),
                (102, 'Sarah Johnson', 'Warehouse', 'Warehouse Associate', 'Hourly', '20', '40', '0'),
                (103, 'Michael Davis', 'Management', 'Store Manager', 'Salary', '1250', '0', '0');
                PRAGMA user_version = 1;";
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    public List<Employee> GetAll()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Employees ORDER BY EmployeeId";
        using var reader = command.ExecuteReader();
        List<Employee> employees = new();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1), department = reader.GetString(2),
                position = reader.GetString(3), type = reader.GetString(4);
            decimal rate = decimal.Parse(reader.GetString(5), System.Globalization.CultureInfo.InvariantCulture);
            decimal quantity = decimal.Parse(reader.GetString(6), System.Globalization.CultureInfo.InvariantCulture);
            decimal commission = decimal.Parse(reader.GetString(7), System.Globalization.CultureInfo.InvariantCulture);
            // ABSTRACTION: Rebuild the appropriate derived Employee object.
            Employee employee = type switch
            {
                "Hourly" => new HourlyEmployee(id, name, department, position, rate, quantity),
                "Salary" => new SalariedEmployee(id, name, department, position, rate),
                "Commission" => new CommissionEmployee(id, name, department, position, rate, quantity, commission),
                _ => throw new InvalidOperationException("Unknown pay type.")
            };
            employees.Add(employee);
        }
        return employees;
    }

    public bool Add(Employee employee) => Save(employee, false);
    public bool Update(Employee employee) => Save(employee, true);

    private bool Save(Employee employee, bool update)
    {
        string type;
        decimal rate, quantity = 0, commission = 0;
        switch (employee)
        {
            case HourlyEmployee h:
                type = "Hourly"; rate = h.HourlyRate; quantity = h.HoursWorked; break;
            case SalariedEmployee s:
                type = "Salary"; rate = s.Salary; break;
            case CommissionEmployee c:
                type = "Commission"; rate = c.BaseSalary; quantity = c.TotalSales;
                commission = c.CommissionRate; break;
            default: throw new ArgumentException("Invalid employee type.");
        }
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = update
            ? "UPDATE Employees SET Name=$name, Department=$department, Position=$position, PayType=$type, Rate=$rate, Quantity=$quantity, CommissionRate=$commission WHERE EmployeeId=$id"
            : "INSERT OR IGNORE INTO Employees VALUES ($id,$name,$department,$position,$type,$rate,$quantity,$commission)";
        command.Parameters.AddWithValue("$id", employee.EmployeeId);
        command.Parameters.AddWithValue("$name", employee.Name);
        command.Parameters.AddWithValue("$department", employee.Department);
        command.Parameters.AddWithValue("$position", employee.Position);
        command.Parameters.AddWithValue("$type", type);
        command.Parameters.AddWithValue("$rate", rate.ToString(System.Globalization.CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$quantity", quantity.ToString(System.Globalization.CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$commission", commission.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return command.ExecuteNonQuery() == 1;
    }

    public bool Delete(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Employees WHERE EmployeeId=$id";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() == 1;
    }
}
