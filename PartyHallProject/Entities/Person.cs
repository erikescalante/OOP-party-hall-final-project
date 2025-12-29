using System;

namespace PartyHallProject.Entities;

public abstract class Person
{
    //variables
    public string Firstname { get; }
    public string Lastname { get; }
    private string? _dni;
    
    //constructor
    protected Person(string firstname, string lastname, string dni)
    {
        Firstname = firstname.Trim().ToLower();
        Lastname = lastname.Trim().ToLower();
        Dni = dni.Trim();
    }
    
    //properties
    private string? Dni
    {
        get => _dni;
        init
        {
            if(value?.Length != 8 || !int.TryParse(value, out _)) 
                throw new ArgumentException("DNI must be 8 digits");
            _dni = value;
        }
    }

    //methods
    public override string ToString() => $"[{Dni}] {Firstname} {Lastname}";
}