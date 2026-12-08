
/*
 * Name: John Tenney
 * Date: December 8, 2026
 * File: IPayable.cs
 * Assignment: SDC320L - Project Week 4
 * Purpose: Defines a common interface for employees
 * that calculate pay.
 */

// Public allows other classes to implement this interface.
public interface IPayable
{
    // Defines the required method without implementing it.
    // Each employee type provides its own pay calculation.
    decimal CalculatePay();
}
