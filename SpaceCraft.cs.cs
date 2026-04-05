using System;
public void main {
    Rocket rocket = new Rocket("Apollo", 1000);
    Satellite satellite = new Satellite("Hubble", 500);
    Shuttle shuttle = new Shuttle("Discovery", 800);

    List<Spacecraft> spacecrafts = new List<Spacecraft> { rocket, satellite, shuttle };
    foreach (var spacecraft in spacecrafts)
{
    spacecraft.DisplayInfo();
}
    rocket.Launch();
    satellite.Launch();
    shuttle.Launch();

    rocket.ConsumeFuel(200);
    satellite.ConsumeFuel(100);
    shuttle.ConsumeFuel(300);

    Coordinates coordinates = new Coordinates(10.5, 20.3, 30.7);
    Console.WriteLine($"Coordinates: X={coordinates.X}, Y={coordinates.Y}, Z={coordinates.Z}");

    Mission mission = new Mission("Mars Exploration", "Mars", 365);
    mission.DisplayMissionInfo();
}
abstract class Spacecraft : IFuelConsumer
{
    public string Name { get; set; }
    private int _fuelLevel;
            public int FuelLevel
            {
                get 
                { 
                     return _fuelLevel; 
                }
                set
                {
                     if (value >= 0)
                    {
                      _fuelLevel = value;
                    }
                }        
            }    
    public Spacecraft(string name, int FuelLevel)
    {
        Name = name;
        FuelLevel = fuelLevel; 
    }
    public abstract void Launch();
    public virtual void Status()
    {
        Console.WriteLine($"Spacecraft: {Name}, Fuel Level: {FuelLevel}");
    }
    public abstract void DisplayInfo();

    public class Rocket : Spacecraft
    {
        public Rocket(string name, int fuelLevel) : base(name, fuelLevel) { }
        public override void Launch()
        {
            Console.WriteLine($"{Name} is launching!");
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Rocket Name: {Name}, Fuel Level: {FuelLevel}");
        }
    }
    public class Satellite : Spacecraft
    {
        public Satellite(string name, int fuelLevel) : base(name, fuelLevel) { }
        public override void Launch()
        {
            Console.WriteLine($"{Name} is launching into orbit!");
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Satellite Name: {Name}, Fuel Level: {FuelLevel}");
        }
    }
    public class Shuttle : Spacecraft
    {
        public Shuttle(string name, int fuelLevel) : base(name, fuelLevel) { }
        public override void Launch()
        {
            Console.WriteLine($"{Name} is launching with crew!");
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Shuttle Name: {Name}, Fuel Level: {FuelLevel}");
        }
    }
    public interface IfuelConsumer
    {
        void ConsumeFuel(double amount);
    }
    public void ConsumeFuel(double amount)
    {
        if (amount > 0 && amount <= FuelLevel)
        {
            FuelLevel -= (int)amount;
            Console.WriteLine($"{Name} consumed {amount} units of fuel. Remaining fuel: {FuelLevel}");
        }
        else
        {
            Console.WriteLine($"Invalid fuel consumption for {Name}. Amount must be positive and less than or equal to current fuel level.");
        }
    }
    public struct Coordinates
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public Coordinates(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }
    public record Mission(string Name, string Destination, int Duration)
    {
        public void DisplayMissionInfo()
        {
            Console.WriteLine($"Mission Name: {Name}, Destination: {Destination}, Launch Date: {Duration}");
        }
    }
}