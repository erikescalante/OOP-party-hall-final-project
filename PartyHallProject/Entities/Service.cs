using System;

namespace partyHall.Entities;

sealed public class Service
{
    //variables
    public string ServiceName {get; private set;}
    public string Description {get; private set;}
    public double Cost {get; private set;}
    
    //constructor
    public Service(string serviceName, string description, double cost)
    {
        ServiceName = serviceName;
        Description = description;
        Cost = cost;
    }
}