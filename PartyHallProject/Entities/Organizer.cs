using System;

namespace partyHall.Entities;

sealed public class Organizer : Employee
{
    //variables
    public double SalaryBonus {get; private set;}
    
    //constructor
    public Organizer(string firstname, string lastname, int dni, int docket, double salary, string job, double salaryBonus) : base(firstname, lastname, dni, docket, salary, job)
    {
        SalaryBonus = salaryBonus;
    }
}