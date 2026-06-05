using System;

namespace PAYROLLMANAGEMENT;

public class PayRollProcessor
{
    private List<Employee> employees { get; set; }

    public PayRollProcessor()
    {
        employees = new List<Employee>();
        
    }

    public void AddEmployee(Employee employee)
    {
        if(employee == null)
        {
            throw new ArgumentNullException("Employee cannot be null");
        }
        employees.Add(employee);
    }

    public Employee? GetEmployeeById(int id)
    {
        var employee = employees.FirstOrDefault(e => e.Id == id);
        return employee;
    }

    public decimal CalculateTotalPayRoll()
    {
        decimal total = 0m;
        foreach (var emp in employees)
        {
            total += emp.CalculateSalary();
        }

        return total;
        
        
        
    }


}