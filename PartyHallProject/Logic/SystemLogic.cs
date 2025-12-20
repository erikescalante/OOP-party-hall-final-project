using System;
using System.Collections.Generic;

using partyHall;
using partyHall.Entities;
using partyHall.Exceptions;

namespace partyHall.Logic;

sealed public class SystemLogic : ISystem
{
    //variable
    private PartyHall hall;
    
    //constructor
    public SystemLogic(PartyHall partyHall)
    {
        hall = partyHall;
    }
    
    //menu methods
    public bool AddService(Event anEvent, Service service, int quantity)
    { 
        if(anEvent == null || service == null)
            throw new NullReferenceException("Service or event null. Impossible to add.");
        if(quantity <= 0)
            return false;
        
        if(anEvent.ExistService(service.ServiceName))
            anEvent.IncreaseServiceQuantity(service, quantity);
        else
            anEvent.AddService(service, quantity);
        
        return true;
    }
    public bool DeleteService(Event anEvent, string nameOfService)
    {
        if(anEvent == null || nameOfService == null)
            throw new NullReferenceException("service or name of service null. Impossible to delete.");
        
        if(!anEvent.ExistService(nameOfService))
            return false;
        
        anEvent.DeleteService(nameOfService);
        return true;
    }
    public bool HireEmployee(Employee employee)
    {
        if(hall == null || employee == null)
            throw new NullReferenceException("hall or employee null. Impossible to operate.");
        
        if(hall.ExistEmployee(employee.Docket))
            return false;
        
        hall.AddEmployee(employee);
        return true;
    }
    public bool DismissEmployee(int docketEmployee)
    {
        if(hall == null)
            throw new NullReferenceException("party hall null. Impossible to dimiss employee.");
        
        if(!hall.ExistEmployee(docketEmployee))
            return false;
        
        hall.QuitEmployee(hall.GetEmployee(docketEmployee));
        return true;
    }
    public bool ReserveHall(Event theEvent)
    {
        if(hall == null)
            throw new NullReferenceException("party hall null. Impossible to make a reservation.");
        
        if(hall.DateOccupied(theEvent.GetDate()))
            throw new DuplicateReservationException($"the requested date ({theEvent.GetDate().Date}) is already occupied");
        
        hall.AddEvent(theEvent);
        return true;
    }
    public bool CancelEvent(int idEvent)
    {
        if(hall == null)
            throw new NullReferenceException("party hall null. Impossible to cancel any event");
        
        if(!hall.ExistEvent(idEvent))
            return false;
        
        Event eventToDelete = hall.GetEvent(idEvent);
        
        hall.QuitEvent(eventToDelete);
        return true;
    }
    public bool? IsCloserThan30(Event anEvent)
    {
        if(anEvent == null)
            return null;
        return true;
    }
}