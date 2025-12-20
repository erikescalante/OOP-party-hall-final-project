using System;
using partyHall.Entities;

namespace partyHall.Logic;

interface ISystem
{
    public bool AddService(Event anEvent, Service service, int quantity);
    public bool DeleteService(Event anEvent, string nameService);
    public bool HireEmployee(Employee employee);
    public bool DismissEmployee(int docket);
    public bool ReserveHall(Event anEvent);
    public bool CancelEvent(int idEvent);
}