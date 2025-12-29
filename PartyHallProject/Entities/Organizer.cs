using System;

namespace PartyHallProject.Entities;

public sealed class Organizer : Employee
{
    //variables
    private double _salaryBonus;
    
    //constructor
    public Organizer(string firstname, string lastname, string dni, string docket, double salary, string job, double salaryBonus) 
        : base(firstname, lastname, dni, docket, salary, job)
    {
        _salaryBonus = salaryBonus;
    }
    
    //properties
    public double SalaryBonus
    {
        get => _salaryBonus;
        private set
        {
            if(value <= 0) throw new ArgumentException("Salary bonus cannot be negative or zero");
            _salaryBonus = value;
        }
    }
    
    //methods
    public override string ToString() => $"{base.ToString()}, Salary bonus: {SalaryBonus}";
}