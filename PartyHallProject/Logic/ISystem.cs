using System;
using PartyHallProject.Entities;

namespace PartyHallProject.Logic;

internal interface ISystem
{
    public bool AddService(string eventIdentify, string serviceName, int quantity);
    public bool DeleteService(string eventIdentify, string nameService);
    public bool HireEmployee(Employee employee);
    public bool DismissEmployee(string docket);
    public bool ReserveHall(Event? anEvent);
    public bool CancelEvent(string idEvent);
}