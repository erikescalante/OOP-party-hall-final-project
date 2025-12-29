using System;

namespace PartyHallProject.Entities;

public sealed class Service
{
    //variables
    public string ServiceName { get; init; }
    private string _description;
    private double _cost;
    //constructor
    public Service(string serviceName, string description, double cost)
    {
        ServiceName = serviceName.Trim().ToLower();
        _description = description.Trim().ToLower();
        Cost = cost;
    }
    
    //property
    public double Cost
    {
        get => _cost;
        private set
        {
            if(value < 0) 
                throw new ArgumentException("Cost cannot be negative");
            _cost = value;
        }
    }
    
    public void UpdateCost(double newCost) => Cost = newCost;
    public override string ToString() => $"{ServiceName}: {_description} [unit cost: {Cost}]";
}