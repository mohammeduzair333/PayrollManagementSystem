using System;

namespace PAYROLLMANAGEMENT;

public class Contractor : Employee
{
    public decimal ContractAmount { get; private set; }

    public Contractor(int id, string name, string email, decimal contractamount)
    : base(id,name,email)
    {
        if(contractamount <= 0)
        {
            throw new ArgumentException("The amount must be greater than zero");
            
        }
        this.ContractAmount = contractamount;
    }


    public override decimal CalculateSalary()
    {
        var salary = ContractAmount;
        return salary;
    }



}