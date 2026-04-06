namespace Uni_Lesson6
{
    // Implementation Inheritance Demo
    // Shows how a derived class inherits implementation from a base class

    // Base class with properties and methods
    public class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }

        public void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping.");
        }

        public virtual void MakeSound()
        {
            Console.WriteLine($"{Name} makes a sound.");
        }
    }

    // Derived class inherits all properties and methods from Animal
    public class Dog : Animal
    {
        public string Breed { get; set; }

        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }

        // Override the MakeSound method
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} barks: Woof! Woof!");
        }

        // Add new method specific to Dog
        public void Fetch()
        {
            Console.WriteLine($"{Name} is fetching the ball.");
        }
    }

    // Another derived class
    public class Cat : Animal
    {
        public bool IsIndoor { get; set; }

        public Cat(string name, int age, bool isIndoor) : base(name, age)
        {
            IsIndoor = isIndoor;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} meows: Meow! Meow!");
        }

        public void Scratch()
        {
            Console.WriteLine($"{Name} is scratching the furniture.");
        }
    }

    public static class ImplementationInheritanceDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Implementation Inheritance Demo ===\n");

            Dog dog = new Dog("Buddy", 3, "Golden Retriever");
            Console.WriteLine($"Dog: {dog.Name}, Age: {dog.Age}, Breed: {dog.Breed}");
            dog.Eat();      // Inherited method
            dog.Sleep();    // Inherited method
            dog.MakeSound(); // Overridden method
            dog.Fetch();    // Dog-specific method

            Console.WriteLine();

            Cat cat = new Cat("Whiskers", 2, true);
            Console.WriteLine($"Cat: {cat.Name}, Age: {cat.Age}, Indoor: {cat.IsIndoor}");
            cat.Eat();      // Inherited method
            cat.Sleep();    // Inherited method
            cat.MakeSound(); // Overridden method
            cat.Scratch();  // Cat-specific method

            Console.WriteLine();
        }
    }
}
