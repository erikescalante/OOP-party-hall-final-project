using System;
using System.Collections.Generic;

using PartyHallProject.Entities;

namespace PartyHallProject.Logic;

/*CLASS WHERE ALL THE LOGIC FOR THE PROGRAM WILL BE INSTANCED*/
   
public sealed class SystemLogic : ISystem, ISubSystem
{
    //variable
    private PartyHall _hall;
    
    //constructor
    public SystemLogic(PartyHall partyHall) => _hall = partyHall;
    
    /*MAIN MENU METHODS*/
    
    /*by ISystem*/
    public bool AddService(string eventIdentify, string serviceName, int quantity)
    { 
        if(quantity <= 0)
            throw new ArgumentException("Quantity cannot be negative or zero.");
        
        var anEvent = _hall.Get<Event>(eventIdentify);
        var service = _hall.Get<Service>(serviceName);
        
        if(anEvent == null || service == null || !_hall.Exist<Service>(service.ServiceName) || !_hall.Exist<Event>(anEvent.Id))
            return false;

        if(anEvent.AlreadyService(service.ServiceName))
            anEvent.IncreaseServiceQuantity(service, quantity);
        else
            anEvent.AddService(service, quantity);
        
        return true;
    }
    public bool DeleteService(string eventIdentify, string nameOfService)
    {
        var anEvent = _hall.Get<Event>(eventIdentify);
        
        if(anEvent == null || !_hall.Exist<Service>(nameOfService) || !anEvent.AlreadyService(nameOfService))
            return false;
        
        anEvent.RemoveService(nameOfService);
        return true;
    }
    public bool HireEmployee(Employee employee)
    {
        if(_hall.Exist<Employee>(employee.Docket))
            return false;
        
        _hall.Add<Employee>(employee);
        return true;
    }
    public bool DismissEmployee(string docketEmployee)
    {
        if(!_hall.Exist<Employee>(docketEmployee))
            return false;
        
        _hall.Quit<Employee>(docketEmployee);
        return true;
    }
    public bool ReserveHall(Event? theEvent)
    {
        if(theEvent == null || _hall.Exist<Event>(theEvent.Id))
            throw new NullReferenceException("Event null. Impossible to make a reservation.");
        _hall.Add<Event>(theEvent);
        return true;
    }
    public bool CancelEvent(string idEvent)
    {
        if(!_hall.Exist<Event>(idEvent))
            return false;
        
        _hall.Quit<Event>(idEvent);
        return true;
    }
    //BY ISubSystem
    public void PrintEvents()
    {
        var events = _hall.GetEventsList();

        if (events.Count == 0)
        {
            Console.WriteLine("   --No events to display.");
            return;
        }
        
        foreach(var eventIndex in events)
            Console.WriteLine(eventIndex.ToString());
    }
    public void PrintEmployees()
    {
        var employees = _hall.GetEmployeesList();

        if (employees.Count == 0)
        {
            Console.WriteLine("   --No events to display.");
            return;
        }
        
        foreach(var employeeIndex in employees)
            Console.WriteLine(employeeIndex.ToString());
    }

    public void PrintCustomers()
    {
        var events = _hall.GetEventsList();

        if (events.Count == 0)
        {
            Console.WriteLine("   --No events to display.");
            return;
        }
        
        foreach(var eventIndex in events)
            if(eventIndex.Client != null)
                Console.WriteLine(eventIndex.Client.ToString());
    }

    public void PrintEvents(int month)
    {
        var events = _hall.GetEventsList();

        if (events.Count == 0)
        {
            Console.WriteLine("   --No events to display.");
            return;
        }
        
        var index = 0;
        foreach (var eventIndex in events)
            if (eventIndex.GetDate().Month == month)
            {
                Console.WriteLine(eventIndex.ToString());
                index++;
            }
        
        if(index == 0)
            Console.WriteLine("   --No events to display.");
    }
    
    /*other methods*/
    public void ListingServices()
    {
        var services = _hall.GetServicesList();
        foreach(var srv in services)
            Console.WriteLine($">> {srv}");
    }
    public void ListingOrganizers()
    {
        var employees = _hall.GetEmployeesList();
        foreach(var employee in employees.Where(e => e is Organizer))
            Console.WriteLine($">> {employee}");
    }
}