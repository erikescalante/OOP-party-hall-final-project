using System;
using System.Collections.Generic;
using System.Linq;

namespace PartyHallProject.Entities;

public sealed class Event
{
    //variables
    public string Id { get; init; }
    public Customer? Client { get; init; }
    private string _eventType;
    private double _deposit;
    public Organizer? InCharge { get; private set; }
    private DateTime _eventDate;
    private List<(Service service, int quantity)> _listOfServices;
    
    //constructors
    public Event(string id, string eventType)
    {
        Id = id.Trim().ToUpper();
        _eventType = eventType.Trim().ToLower();
        _listOfServices = [];
    }
    public Event(string id, string eventType, Customer client, DateTime eventDate)
    {
        Id = id.Trim().ToUpper();
        _eventType = eventType.Trim().ToLower();
        Client = client;
        _eventDate = eventDate.Date;
        _listOfServices = [];
    }
    
    //properties
    public double Deposit
    {
        get => _deposit;
        set
        {
            if(value < 0) throw new ArgumentException("Deposit cannot be negative");
            _deposit = value;
        }
    }
    
    public double TotalCost
    {
        get => _listOfServices.Sum(srv => srv.service.Cost * srv.quantity);
    }
    
    //methods
    public void AddOrganizer(Organizer organizer) => InCharge = organizer;
    
    public bool AlreadyService(string nameOfService) => _listOfServices.Any(s => s.service.ServiceName == nameOfService);
    
    public void AddService(Service service, int quantity)
    {
        if(quantity <= 0) throw new ArgumentException("Quantity cannot be negative or zero");
        _listOfServices.Add((service, quantity));
    }
    
    public void IncreaseServiceQuantity(Service service, int plus)
    {
        var i = _listOfServices.FindIndex(s => s.service == service);
        var tupleService = _listOfServices[i];
        tupleService.quantity += plus; 
        _listOfServices[i] = tupleService;
    }
    public void RemoveService(string nameOfService)
    {
        var srvDelete = _listOfServices.First(s => s.service.ServiceName == nameOfService);
        _listOfServices.Remove(srvDelete);
    }
    
    public DateTime GetDate() => _eventDate;
    
    public bool CloserThan30() => GetDate().Date - DateTime.Today.Date < TimeSpan.FromDays(30);

    public override string ToString()
    {
        if(Client == null)
            return $"{Id}- {_eventType}, current cost: {TotalCost} ({_eventDate}) - client unknown";
        
        return $"{Id}- {_eventType}, current cost: {TotalCost}, ({_eventDate}) - client {Client.Lastname}, {Client.Firstname}";
        
    }
}   