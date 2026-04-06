namespace Uni_Lesson6
{
    // Virtual and Abstract Methods Demo
    // Shows the differences between virtual and abstract methods

    public abstract class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        protected int speed;

        protected Vehicle(string brand, string model)
        {
            Brand = brand;
            Model = model;
            speed = 0;
        }

        // ABSTRACT METHOD: No implementation, must be overridden
        public abstract void Start();

        // ABSTRACT METHOD: No implementation, must be overridden
        public abstract void Stop();

        // VIRTUAL METHOD: Has default implementation, can be overridden (optional)
        public virtual void Accelerate()
        {
            speed += 10;
            Console.WriteLine($"{Brand} {Model} accelerating. Speed: {speed} km/h");
        }

        // VIRTUAL METHOD: Has default implementation, can be overridden (optional)
        public virtual void Brake()
        {
            speed = Math.Max(0, speed - 10);
            Console.WriteLine($"{Brand} {Model} braking. Speed: {speed} km/h");
        }

        // CONCRETE METHOD: Cannot be overridden (unless marked virtual)
        public void DisplayInfo()
        {
            Console.WriteLine($"Vehicle: {Brand} {Model}");
        }
    }

    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car(string brand, string model, int numberOfDoors) 
            : base(brand, model)
        {
            NumberOfDoors = numberOfDoors;
        }

        // MUST override abstract method
        public override void Start()
        {
            Console.WriteLine($"{Brand} {Model}: Turning key, engine starting...");
        }

        // MUST override abstract method
        public override void Stop()
        {
            speed = 0;
            Console.WriteLine($"{Brand} {Model}: Engine stopped. Speed: {speed} km/h");
        }

        // OPTIONAL: Override virtual method with custom implementation
        public override void Accelerate()
        {
            speed += 15; // Cars accelerate faster
            Console.WriteLine($"{Brand} {Model} car accelerating smoothly. Speed: {speed} km/h");
        }

        // NOT overriding Brake() - will use base implementation
    }

    public class Motorcycle : Vehicle
    {
        public bool HasSidecar { get; set; }

        public Motorcycle(string brand, string model, bool hasSidecar) 
            : base(brand, model)
        {
            HasSidecar = hasSidecar;
        }

        // MUST override abstract method
        public override void Start()
        {
            Console.WriteLine($"{Brand} {Model}: Pressing starter button, vroom vroom!");
        }

        // MUST override abstract method
        public override void Stop()
        {
            speed = 0;
            Console.WriteLine($"{Brand} {Model}: Motorcycle engine off. Speed: {speed} km/h");
        }

        // OPTIONAL: Override virtual method
        public override void Accelerate()
        {
            speed += 20; // Motorcycles accelerate even faster
            Console.WriteLine($"{Brand} {Model} motorcycle accelerating quickly! Speed: {speed} km/h");
        }

        // OPTIONAL: Override virtual method
        public override void Brake()
        {
            speed = Math.Max(0, speed - 15);
            Console.WriteLine($"{Brand} {Model} motorcycle braking hard. Speed: {speed} km/h");
        }
    }

    public class Truck : Vehicle
    {
        public double CargoCapacity { get; set; }

        public Truck(string brand, string model, double cargoCapacity) 
            : base(brand, model)
        {
            CargoCapacity = cargoCapacity;
        }

        // MUST override abstract method
        public override void Start()
        {
            Console.WriteLine($"{Brand} {Model}: Heavy engine starting with a roar!");
        }

        // MUST override abstract method
        public override void Stop()
        {
            speed = 0;
            Console.WriteLine($"{Brand} {Model}: Heavy vehicle stopped. Speed: {speed} km/h");
        }

        // Override virtual method
        public override void Accelerate()
        {
            speed += 5; // Trucks accelerate slowly
            Console.WriteLine($"{Brand} {Model} truck accelerating slowly. Speed: {speed} km/h");
        }

        // Override virtual method
        public override void Brake()
        {
            speed = Math.Max(0, speed - 5);
            Console.WriteLine($"{Brand} {Model} truck braking gradually. Speed: {speed} km/h");
        }
    }

    public static class VirtualAndAbstractMethodsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Virtual and Abstract Methods Demo ===\n");

            Console.WriteLine("--- Car Demo ---");
            Car car = new Car("Toyota", "Camry", 4);
            car.DisplayInfo();
            car.Start();        // Overridden abstract method
            car.Accelerate();   // Overridden virtual method
            car.Accelerate();
            car.Brake();        // Uses base virtual method (not overridden)
            car.Stop();         // Overridden abstract method
            Console.WriteLine();

            Console.WriteLine("--- Motorcycle Demo ---");
            Motorcycle motorcycle = new Motorcycle("Harley-Davidson", "Street 750", false);
            motorcycle.DisplayInfo();
            motorcycle.Start();      // Overridden abstract method
            motorcycle.Accelerate(); // Overridden virtual method
            motorcycle.Accelerate();
            motorcycle.Brake();      // Overridden virtual method
            motorcycle.Stop();       // Overridden abstract method
            Console.WriteLine();

            Console.WriteLine("--- Truck Demo ---");
            Truck truck = new Truck("Volvo", "FH16", 25.5);
            truck.DisplayInfo();
            truck.Start();      // Overridden abstract method
            truck.Accelerate(); // Overridden virtual method
            truck.Accelerate();
            truck.Accelerate();
            truck.Brake();      // Overridden virtual method
            truck.Stop();       // Overridden abstract method
            Console.WriteLine();

            Console.WriteLine("KEY DIFFERENCES:");
            Console.WriteLine("1. ABSTRACT METHODS:");
            Console.WriteLine("   - No implementation in base class");
            Console.WriteLine("   - MUST be overridden in derived classes");
            Console.WriteLine("   - Only exist in abstract classes");
            Console.WriteLine();
            Console.WriteLine("2. VIRTUAL METHODS:");
            Console.WriteLine("   - Have default implementation in base class");
            Console.WriteLine("   - CAN be overridden in derived classes (optional)");
            Console.WriteLine("   - Can exist in both abstract and concrete classes");
            Console.WriteLine();
        }
    }
}
