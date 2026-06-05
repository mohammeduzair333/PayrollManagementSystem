using System;

namespace PAYROLLMANAGEMENT;

public abstract class Employee
{
    public int Id { get; private set; }
    public String? Name { get; private set; }
    public String? Email { get; private set; }
    protected Employee(int id , string name, string email)
    {

        this.Id = id;
        this.Name = name;
        this.Email = email;
        
    }

    public abstract decimal CalculateSalary();


}