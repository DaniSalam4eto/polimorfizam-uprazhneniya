public class Car : Vehicle
{
    public Car(decimal fuelQuantity, decimal fuelConsumption)
        : base(fuelQuantity, fuelConsumption)
    {
    }

    protected override decimal AirConditionerConsumption => 0.9m;
}
