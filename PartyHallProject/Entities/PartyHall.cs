using System;
using System.Collections.Generic;

using PartyHallProject.Logic;

namespace PartyHallProject.Entities;

public sealed class PartyHall : IHallLogic
{
    //variables
    public string Name { get; init; }
    private List<Event> _events;
    private List<Employee> _employees;
    private List<Service> _services;

    //constructor
    public PartyHall(string name)
    {
        Name = name.Trim().ToUpper();
        _events = [];
        _employees = [];
        _services = [];
    }

    //methods
    
    //hall logic
    public bool Exist<T>(string entityIdentify) where T: class
    {
        if (string.IsNullOrEmpty(entityIdentify))
            return false;
        
        if(typeof(T) == typeof(Event))
            return _events.Any(v => string.Equals(v.Id, entityIdentify, StringComparison.OrdinalIgnoreCase));
        
        if(typeof(T) == typeof(Employee))
            return _employees.Any(e => string.Equals(e.Docket, entityIdentify, StringComparison.OrdinalIgnoreCase));
        
        if(typeof(T) == typeof(Service))
            return _services.Any(s => string.Equals(s.ServiceName, entityIdentify, StringComparison.OrdinalIgnoreCase));
        
        return false;
    }

    public T? Get<T>(string entityIdentify) where T: class
    {
        if (!Exist<T>(entityIdentify))
            return null;
        
        if(typeof(T) == typeof(Event))
            return (T?)(Object?)_events.FirstOrDefault(v => string.Equals(v.Id, entityIdentify, StringComparison.OrdinalIgnoreCase));
        
        if(typeof(T) == typeof(Employee))
            return (T?)(Object?)_employees.FirstOrDefault(e => string.Equals(e.Docket, entityIdentify, StringComparison.OrdinalIgnoreCase));
        
        if(typeof(T) == typeof(Service))
            return (T?)(Object?)_services.FirstOrDefault(s => string.Equals(s.ServiceName, entityIdentify, StringComparison.OrdinalIgnoreCase));
        
        return null;
    }

    public void Add<T>(T hallEntity) where T: class
    {
        if(hallEntity is Event)
            _events.Add(hallEntity as Event);
        if(hallEntity is Employee)
            _employees.Add(hallEntity as Employee);
        if(hallEntity is Service)
            _services.Add(hallEntity as Service);
    }
    
    public void Quit<T>(string entityIdentify) where T: class
    {
        if (string.IsNullOrEmpty(entityIdentify) || !Exist<T>(entityIdentify))
            return;
        
        var entity = Get<T>(entityIdentify);
        
        if(entity is Event)
            _events.Remove(entity as Event);
        if(entity is Employee)
            _employees.Remove(entity as Employee);
        if(entity is Service)
            _services.Remove(entity as Service);
    }

    public bool DateOccupied(DateTime date) => _events.Any(v => v.GetDate() == date.Date);

    public IReadOnlyList<Event> GetEventsList() => _events.AsReadOnly();

    public IReadOnlyList<Employee> GetEmployeesList() => _employees.AsReadOnly();
    
    public IReadOnlyList<Service> GetServicesList() => _services.AsReadOnly();
    
    public List<string> OrganizerEvents(string organizerDocket) => 
        _events.Where(e => e.InCharge == Get<Employee>(organizerDocket))
            .Select(e => e.Id)
            .ToList();
}