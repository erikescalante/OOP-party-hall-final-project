using System;

namespace partyHall.Entities;

abstract public class Person
{
    //variables
    public string Firstname {get; protected set;}
    public string Lastname {get; protected set;}
    public int Dni {get; protected set;}
    
    //constructor
    protected Person(string firstname, string lastname, int dni)
    {
        FirstName = firstname;
        Lastname = lastname;
        Dni = dni;
    }
}