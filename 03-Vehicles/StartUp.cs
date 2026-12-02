using System;
using System.Globalization;

public class StartUp
{
    public static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        string[] carInfo = Console.ReadLine().Split();
        string[] truckInfo = Console.ReadLine().Split();

        Car car = new Car(decimal.Parse(carInfo[1]), decimal.Parse(carInfo[2]));
        Truck truck = new Truck(decimal.Parse(truckInfo[1]), decimal.Parse(truckInfo[2]));

        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            string[] tokens = Console.ReadLine().Split();
            string command = tokens[0];
            string type = tokens[1];
            decimal value = decimal.Parse(tokens[2]);

            Vehicle vehicle = type == "Car" ? (Vehicle)car : truck;

            if (command == "Drive")
            {
                vehicle.Drive(value);
            }
            else
            {
                vehicle.Refuel(value);
            }
        }

        Console.WriteLine($"Car: {car.FuelQuantity:F2}");
        Console.WriteLine($"Truck: {truck.FuelQuantity:F2}");
    }
}
