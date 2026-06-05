using System;

namespace PAYROLLMANAGEMENT;

public class Program

{


   public static void Main(string[] args)
    {

var payroll = new PayRollProcessor();

payroll.AddEmployee( new FullTimeEmployee(1,"Uzair", "uzair@gmail.com", 80000,10000));

payroll.AddEmployee(new PartTimeEmployee( 2,"Tom","tom@gmail.com",500,100));

payroll.AddEmployee(new Contractor(3,"John","john@gmail.com",50000));

    Console.WriteLine( $"Total Payroll: {payroll.CalculateTotalPayRoll()}");


    }


}
