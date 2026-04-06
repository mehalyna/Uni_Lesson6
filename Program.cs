namespace Uni_Lesson6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════════════════════╗");
                Console.WriteLine("║     C# OOP Concepts - Lesson 6 Demo Menu          ║");
                Console.WriteLine("╚════════════════════════════════════════════════════╝");
                Console.WriteLine();
                Console.WriteLine("1. Implementation Inheritance Demo");
                Console.WriteLine("2. Abstract Class Demo");
                Console.WriteLine("3. Interface vs Abstract Class Demo");
                Console.WriteLine("4. Virtual & Abstract Methods Demo");
                Console.WriteLine("5. Sealed Classes and Methods Demo");
                Console.WriteLine("6. Run All Demos");
                Console.WriteLine("0. Exit");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ImplementationInheritanceDemo.Run();
                        break;
                    case "2":
                        AbstractClassDemo.Run();
                        break;
                    case "3":
                        InterfaceVsAbstractClassDemo.Run();
                        break;
                    case "4":
                        VirtualAndAbstractMethodsDemo.Run();
                        break;
                    case "5":
                        SealedClassesAndMethodsDemo.Run();
                        break;
                    case "6":
                        RunAllDemos();
                        break;
                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Press any key to return to menu...");
                Console.ReadKey();
            }
        }

        static void RunAllDemos()
        {
            ImplementationInheritanceDemo.Run();
            Console.WriteLine("\n" + new string('=', 60) + "\n");

            AbstractClassDemo.Run();
            Console.WriteLine("\n" + new string('=', 60) + "\n");

            InterfaceVsAbstractClassDemo.Run();
            Console.WriteLine("\n" + new string('=', 60) + "\n");

            VirtualAndAbstractMethodsDemo.Run();
            Console.WriteLine("\n" + new string('=', 60) + "\n");

            SealedClassesAndMethodsDemo.Run();
        }
    }
}
