namespace Uni_Lesson6
{
    // Interface vs Abstract Class Demo
    // Shows the differences and when to use each

    // INTERFACE: Defines a contract (what to do)
    // - Cannot have fields
    // - All members are public by default
    // - A class can implement multiple interfaces
    // - No constructors
    public interface IPayable
    {
        decimal CalculatePay();
        void ProcessPayment();
    }

    public interface IIdentifiable
    {
        string Id { get; set; }
        void DisplayId();
    }

    // ABSTRACT CLASS: Provides partial implementation (how to do it)
    // - Can have fields, constructors, and access modifiers
    // - Can have both abstract and concrete methods
    // - A class can inherit from only one abstract class
    // - Can maintain state
    public abstract class Employee
    {
        // Fields and properties with different access modifiers
        public string Name { get; set; }
        public string Department { get; set; }
        protected decimal BaseSalary { get; set; }

        protected Employee(string name, string department, decimal baseSalary)
        {
            Name = name;
            Department = department;
            BaseSalary = baseSalary;
        }

        // Abstract method
        public abstract void Work();

        // Concrete method with implementation
        public void TakeBreak()
        {
            Console.WriteLine($"{Name} is taking a break.");
        }

        // Virtual method that can be overridden
        public virtual void AttendMeeting()
        {
            Console.WriteLine($"{Name} is attending a meeting.");
        }
    }

    // Class inheriting from abstract class and implementing multiple interfaces
    public class FullTimeEmployee : Employee, IPayable, IIdentifiable
    {
        public string Id { get; set; }
        private decimal bonus;

        public FullTimeEmployee(string name, string department, decimal baseSalary, string id, decimal bonus)
            : base(name, department, baseSalary)
        {
            Id = id;
            this.bonus = bonus;
        }

        public override void Work()
        {
            Console.WriteLine($"{Name} is working full-time in {Department}.");
        }

        public decimal CalculatePay()
        {
            return BaseSalary + bonus;
        }

        public void ProcessPayment()
        {
            Console.WriteLine($"Processing full-time payment for {Name}: ${CalculatePay():F2}");
        }

        public void DisplayId()
        {
            Console.WriteLine($"Employee ID: {Id}");
        }
    }

    public class Contractor : Employee, IPayable, IIdentifiable
    {
        public string Id { get; set; }
        private int hoursWorked;
        private decimal hourlyRate;

        public Contractor(string name, string department, int hoursWorked, decimal hourlyRate, string id)
            : base(name, department, 0) // Contractors don't have base salary
        {
            this.hoursWorked = hoursWorked;
            this.hourlyRate = hourlyRate;
            Id = id;
        }

        public override void Work()
        {
            Console.WriteLine($"{Name} is working as a contractor in {Department}.");
        }

        public decimal CalculatePay()
        {
            return hoursWorked * hourlyRate;
        }

        public void ProcessPayment()
        {
            Console.WriteLine($"Processing contractor payment for {Name}: ${CalculatePay():F2}");
        }

        public void DisplayId()
        {
            Console.WriteLine($"Contractor ID: {Id}");
        }

        public override void AttendMeeting()
        {
            Console.WriteLine($"{Name} is attending a client meeting.");
        }
    }

    // A class that only implements interfaces (no inheritance)
    public class Vendor : IPayable, IIdentifiable
    {
        public string Id { get; set; }
        public string CompanyName { get; set; }
        private decimal invoiceAmount;

        public Vendor(string companyName, string id, decimal invoiceAmount)
        {
            CompanyName = companyName;
            Id = id;
            this.invoiceAmount = invoiceAmount;
        }

        public decimal CalculatePay()
        {
            return invoiceAmount;
        }

        public void ProcessPayment()
        {
            Console.WriteLine($"Processing vendor payment for {CompanyName}: ${CalculatePay():F2}");
        }

        public void DisplayId()
        {
            Console.WriteLine($"Vendor ID: {Id}");
        }
    }

    public static class InterfaceVsAbstractClassDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Interface vs Abstract Class Demo ===\n");

            FullTimeEmployee ftEmployee = new FullTimeEmployee("John Doe", "IT", 5000, "E001", 1000);
            ftEmployee.DisplayId();
            ftEmployee.Work();
            ftEmployee.TakeBreak();
            ftEmployee.ProcessPayment();
            Console.WriteLine();

            Contractor contractor = new Contractor("Jane Smith", "Marketing", 160, 50, "C001");
            contractor.DisplayId();
            contractor.Work();
            contractor.AttendMeeting();
            contractor.ProcessPayment();
            Console.WriteLine();

            Vendor vendor = new Vendor("Tech Supplies Inc.", "V001", 15000);
            vendor.DisplayId();
            vendor.ProcessPayment();
            Console.WriteLine();

            // Polymorphism with interfaces
            Console.WriteLine("Processing all payments:");
            List<IPayable> payables = new List<IPayable> { ftEmployee, contractor, vendor };
            foreach (var payable in payables)
            {
                payable.ProcessPayment();
            }
            Console.WriteLine();

            // Polymorphism with abstract class (only works for Employee types)
            Console.WriteLine("All employees working:");
            List<Employee> employees = new List<Employee> { ftEmployee, contractor };
            foreach (var employee in employees)
            {
                employee.Work();
            }
            Console.WriteLine();

            Console.WriteLine("KEY DIFFERENCES:");
            Console.WriteLine("1. Abstract Class: Single inheritance, can have state and implementation");
            Console.WriteLine("2. Interface: Multiple implementation, defines contract only");
            Console.WriteLine("3. Use Abstract Class: For 'is-a' relationship with shared implementation");
            Console.WriteLine("4. Use Interface: For 'can-do' relationship and multiple behaviors");
            Console.WriteLine();
        }
    }
}
