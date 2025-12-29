using System;

namespace PartyHallProject.Entities;

public class Employee : Person
{
    //variables
    private string _docket;
    private double _salary;
    private string _job;
    
    //constructor
    public Employee(string firstname, string lastname, string dni, string docket, double salary, string job) : base(firstname, lastname, dni)
    {
        Docket = docket.Trim().ToUpper();
        Salary = salary;
        _job = job.Trim().ToLower();
    }
    
    //properties
    public string Docket
    {
        get => _docket;
        private init
        {
            if(value.Trim().Length == 0) throw new ArgumentException("Docket cannot be empty");
            _docket = value;
        }
    }
    private double Salary
    {
        get => _salary;
        init
        {
            if(value <= 0) throw new ArgumentException("Salary cannot be negative or zero");
            _salary = value;
        }
    }
    
    //methods
    public override string ToString() => $"{base.ToString()}, Docket: {Docket}, Salary: {Salary}, Job: {_job}";
}