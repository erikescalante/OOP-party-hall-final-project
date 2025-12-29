using System;

namespace PartyHallProject.Entities;

public sealed class Customer : Person
{
    //variables
    private string _contact;
    
    //constructor
    public Customer(string firstname, string lastname, string dni, string contact) : base(firstname, lastname, dni)
    {
        _contact = contact.Trim().ToLower();
    }
    
    //methods
    public override string ToString() => $"{base.ToString()}, Contact: {_contact}";
}