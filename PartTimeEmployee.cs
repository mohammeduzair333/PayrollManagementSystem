using System;

namespace PAYROLLMANAGEMENT;

public class PartTimeEmployee : Employee
{
    public decimal HourlyRate { get; private set; }
    public decimal HoursWorked { get; private set; }

    public PartTimeEmployee(int id, string name, string email, decimal hourlyrate, decimal hoursWorked)
    : base(id,name,email)
    {
        if(hourlyrate < 0)
        {
            throw new ArgumentException("Hourly rate cannot be negative");

        }
        if(hoursWorked < 0)
        {
            throw new ArgumentException("Hours worked cannot be negative");
        }
        this.HourlyRate = hourlyrate;
        this.HoursWorked = hoursWorked;
    }


    public override decimal CalculateSalary()
    {
        var salary = HourlyRate * HoursWorked;
        return salary;
    }



}