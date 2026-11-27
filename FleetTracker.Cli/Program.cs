using FleetTracker.Core;

var vehicle = new Vehicle
{
    Id = Guid.NewGuid(),
    Name = "Excavator 3000",
    Type = VehicleType.Excavator,
    Status = VehicleStatus.Active,
    EngineHours = 1200,
    purchasePrice = 75000.00m,
    PurchaseDate = new DateOnly(2022, 5, 15)
};

var vehicle2 = new Vehicle
{
    Id = Guid.NewGuid(),
    Name = "Bulldozer 5000",
    Type = VehicleType.Bulldozer,
    Status = VehicleStatus.Maintenance,
    EngineHours = 800,
    purchasePrice = 95000.00m,
    PurchaseDate = new DateOnly(2021, 8, 10)
};

var vehicle3 = new Vehicle
{
    Id = Guid.NewGuid(),
    Name = "Crane 7000",
    Type = VehicleType.Crane,
    Status = VehicleStatus.Active,
    EngineHours = 500,
    purchasePrice = 120000.00m,
    PurchaseDate = new DateOnly(2023, 1, 20)
};

/*Also you can create vehicles like this (Personal Hint)*/

var machine = new Vehicle();
machine.Id = Guid.NewGuid();
machine.Name = "Loader 9000";
machine.Type = VehicleType.Loader;
machine.Status = VehicleStatus.Active;
machine.EngineHours = 300;
machine.purchasePrice = 60000.00m;
machine.PurchaseDate = new DateOnly(2022, 3, 15);

foreach (var v in new[] { vehicle, vehicle2, vehicle3, machine })
{
    Console.WriteLine($"Vehicle ID: {v.Id}");
    Console.WriteLine($"Name: {v.Name}");
    Console.WriteLine($"Type: {v.Type}");
    Console.WriteLine($"Status: {v.Status}");
    Console.WriteLine($"Engine Hours: {v.EngineHours}");
    Console.WriteLine($"Purchase Price: {v.purchasePrice} $");
    Console.WriteLine($"Purchase Date: {v.PurchaseDate}");
    Console.WriteLine();
}

decimal totalPurchasePrice = vehicle.purchasePrice + vehicle2.purchasePrice + vehicle3.purchasePrice + machine.purchasePrice;
Console.WriteLine($"Total Purchase Price of all vehicles: {totalPurchasePrice} $");
Console.WriteLine();
bool validInput = false;
do {
    Console.WriteLine("Enter additional engine hours for the Excavator 3000:");
    int.TryParse(Console.ReadLine(), out var hours);
    if (hours < 0)
    {
        Console.WriteLine("Engine hours cannot be negative. Please enter a valid number.");
    }
    else
    {
        vehicle.EngineHours += hours;
        Console.WriteLine($"Updated Engine Hours for {vehicle.Name}: {vehicle.EngineHours}");
        validInput = true;
    }
} while (!validInput);

