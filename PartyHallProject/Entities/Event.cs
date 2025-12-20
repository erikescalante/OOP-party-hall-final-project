using System;
using System.Collections.Generic;

namespace partyHall.Entities;

sealed public class Event
{
    //variables
    public int Id {get; init;}
    public string EventType {get; private set;}
    public Customer? Client {get; private set;}
    public Organizer InCharge {get; private set;}
    public double Deposit {get; private set;}
    private DateTime EventDate;
    private List<(Service service, int quantity)> ListOfServices;
    
    //constructors
    public Event(int id, string eventType)
    {
        Id = id;
        EventType = eventType;
        ListOfServices = new();
    }
    public Event(int id, string eventType, Customer client, DateTime eventDate)
    {
        Id = id;
        EventType = eventType;
        Client = client;
        EventDate = eventDate.Date;
        ListOfServices = new();
    }
    
    //property
    public double TotalCost
    {
        get
        {
            return ListOfServices.Sum(item => item.service.Cost * item.quantity);
        }
    }
    
    //methods
    public void AddOrganizer(Organizer organizer)
    {
        InCharge = organizer;
    }
    public DateTime GetDate()
    {
        return EventDate;
    }
        public bool ExistService(string nameOfService)
    {
        if(nameOfService == null)
            return false;
        return ListOfServices.Any(s => s.service.ServiceName == nameOfService);
    }
    public void AddService(Service service, int quantity)
    {
        ListOfServices.Add((service, quantity));
    }
    public void IncreaseServiceQuantity(Service service, int plus)
    {
        int i = ListOfServices.FindIndex(s => s.service == service);
        (Service service, int quantity) tupleService = ListOfServices[i];
            tupleService.quantity += plus;
            ListOfServices[i] = tupleService;
    }
    public void DeleteService(string nameOfService)
    {
        (Service service, int quantity) srvDelete = ListOfServices.First(s => s.service.ServiceName == nameOfService);
        ListOfServices.Remove(srvDelete);
    }
}