using System;
using System.Collections.Generic;

namespace partyHall.Entities;

sealed public class PartyHall
{
    //variables
    public string Name { get; private set; }
    private List<Event> Events;
    private List<Employee> Employees;
    
    //constructor
    public PartyHall(string name)
    {
        Name = name;
        Events = new();
        Employees = new();
    }
    
    //methods
    public bool ExistEvent(int eventId)
    {
        return Events.Any(v => v.Id == eventId);
    }
    public Event? GetEvent(int eventId)
    {
        return Events.FirstOrDefault(v => v.Id == eventId);
    }
    public void AddEvent(Event anEvent)
    {
        Events.Add(anEvent);
    }
    public void QuitEvent(Event anEvent)
    {
        Events.Remove(anEvent);
    }
    public bool ExistEmployee(int docket)
    {
        return Employees.Any(m => m.Docket == docket);
    }
    public Employee? GetEmployee(int docket)
    {
        return Employees.FirstOrDefault(m => m.Docket == docket);
    }
    public void AddEmployee(Employee anEmployee)
    {
        Employees.Add(anEmployee);
    }
    public void QuitEmployee(Employee anEmployee)
    {
        Employees.Remove(anEmployee);
    }
    public bool IsOrganizer(int docket)
    {
        Employee? worker = GetEmployee(docket);
        if(worker != null)
            if(worker is Organizer)
                return true;
        return false;
    }
    public bool DateOccupied(DateTime date)
    {
        return Events.Any(v => v.GetDate() == date.Date);
    }
}