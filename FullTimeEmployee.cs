using System;

namespace PAYROLLMANAGEMENT;

public class FullTimeEmployee : Employee
{
    public decimal MonthlySalary { get; private set; }
    public decimal Bonus { get; private set; }

    public FullTimeEmployee(int id, string name, string email, decimal monthlysalary, decimal bonus)
    : base(id,name,email)
    {
        this.MonthlySalary = monthlysalary;
        this.Bonus = bonus;
    }


    public override decimal CalculateSalary()
    {
        var salary = MonthlySalary + Bonus;
        return salary;
    }


    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Email: {Email}";
    }

}