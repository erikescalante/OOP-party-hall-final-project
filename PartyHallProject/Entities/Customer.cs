using System;

namespace partyHall.Entities;

sealed public class Customer : Person
{
    //variables
    public string Contact {get; private set;}
    
    //constructor
    public Customer(string firstname, string lastname, int dni, string contact) : base(firstname, lastname, dni)
    {
        Contact = contact;
    }
}