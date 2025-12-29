using System;
using System.Collections.Generic;
using PartyHallProject.Entities;

namespace PartyHallProject.Logic;

internal interface ISubSystem
{
    public void PrintEvents();
    public void PrintEvents(int month);
    public void PrintCustomers();
    public void PrintEmployees();
}