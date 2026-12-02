public class Truck : Vehicle
{
    private const decimal TankHoleFactor = 0.95m;

    public Truck(decimal fuelQuantity, decimal fuelConsumption)
        : base(fuelQuantity, fuelConsumption)
    {
    }

    protected override decimal AirConditionerConsumption => 1.6m;

    public override void Refuel(decimal liters)
    {
        base.Refuel(liters * TankHoleFactor);
    }
}
