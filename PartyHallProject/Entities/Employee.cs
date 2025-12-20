using System;

namespace partyHall.Entities;

public class Employee : Person
{
    //variables
    public int Docket {get; protected set;}
    public double Salary {get; protected set;}
    public string Job {get; protected set;}
    
    //constructor
    public Employee(string firstname, string lastname, int dni, int docket, double salary, string job) : base(firstname, lastname, dni)
    {
        Docket = docket;
        Salary = salary;
        Job = job;
    }
}