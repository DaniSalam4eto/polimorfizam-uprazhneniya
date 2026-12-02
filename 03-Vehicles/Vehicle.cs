using System;
using System.Linq;

public abstract class Vehicle
{
    protected Vehicle(decimal fuelQuantity, decimal fuelConsumption)
    {
        this.FuelQuantity = fuelQuantity;
        this.FuelConsumption = fuelConsumption;
    }

    public decimal FuelQuantity { get; protected set; }

    public decimal FuelConsumption { get; }

    protected abstract decimal AirConditionerConsumption { get; }

    public void Drive(decimal distance)
    {
        decimal needed = distance * (this.FuelConsumption + this.AirConditionerConsumption);

        if(needed > this.FuelQuantity)
        {
            Console.WriteLine($"{this.GetType().Name} needs refueling");
            return;
        }

        this.FuelQuantity -= needed;
        Console.WriteLine($"{this.GetType().Name} travelled {distance} km");
    }

    public virtual void Refuel(decimal liters)
    {
        this.FuelQuantity += liters;
    }
}
