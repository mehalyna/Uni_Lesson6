namespace Uni_Lesson6
{
    // Sealed Classes and Methods Demo
    // Sealed prevents inheritance or further overriding

    // Regular base class
    public class Document
    {
        public string Title { get; set; }
        public string Content { get; set; }

        public Document(string title, string content)
        {
            Title = title;
            Content = content;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Content: {Content}");
        }

        public virtual void Save()
        {
            Console.WriteLine($"Saving document: {Title}");
        }

        public virtual void Print()
        {
            Console.WriteLine($"Printing document: {Title}");
        }
    }

    // Derived class with sealed method
    public class SecureDocument : Document
    {
        public string EncryptionKey { get; set; }

        public SecureDocument(string title, string content, string encryptionKey)
            : base(title, content)
        {
            EncryptionKey = encryptionKey;
        }

        // Override and SEAL the Save method - cannot be overridden further
        public sealed override void Save()
        {
            Console.WriteLine($"Encrypting with key: {EncryptionKey}");
            Console.WriteLine($"Saving secure document: {Title}");
        }

        // Regular override - can still be overridden in derived classes
        public override void Display()
        {
            Console.WriteLine("=== SECURE DOCUMENT ===");
            base.Display();
            Console.WriteLine($"Encryption: Enabled");
        }
    }

    // Further derived class
    public class TopSecretDocument : SecureDocument
    {
        public string AccessLevel { get; set; }

        public TopSecretDocument(string title, string content, string encryptionKey, string accessLevel)
            : base(title, content, encryptionKey)
        {
            AccessLevel = accessLevel;
        }

        // Cannot override Save() because it's sealed in SecureDocument
        // This would cause a compilation error:
        // public override void Save() { ... }

        // Can override Display() because it's not sealed
        public override void Display()
        {
            Console.WriteLine("=== TOP SECRET DOCUMENT ===");
            Console.WriteLine($"Access Level: {AccessLevel}");
            base.Display();
        }

        // Can override Print() because it's not sealed
        public override void Print()
        {
            Console.WriteLine($"Printing top secret document: {Title} (Access Level: {AccessLevel})");
        }
    }

    // SEALED CLASS - cannot be inherited
    public sealed class FinalDocument : Document
    {
        public DateTime CreatedDate { get; set; }

        public FinalDocument(string title, string content, DateTime createdDate)
            : base(title, content)
        {
            CreatedDate = createdDate;
        }

        public override void Display()
        {
            Console.WriteLine("=== FINAL DOCUMENT (Cannot be inherited) ===");
            base.Display();
            Console.WriteLine($"Created: {CreatedDate:yyyy-MM-dd}");
        }

        public override void Save()
        {
            Console.WriteLine($"Final save of document: {Title}");
        }
    }

    // This would cause a compilation error because FinalDocument is sealed:
    // public class ExtendedFinalDocument : FinalDocument { ... }

    // Example with sealed class from .NET Framework
    public class StringExample
    {
        public void DemonstrateSystemString()
        {
            // System.String is a sealed class
            // You cannot inherit from it:
            // public class MyString : string { } // This won't compile

            string text = "Hello, World!";
            Console.WriteLine($"String (sealed class): {text}");
        }
    }

    // Practical example: Mathematical constants class
    public sealed class MathConstants
    {
        // Private constructor prevents instantiation
        private MathConstants() { }

        public const double Pi = 3.14159265359;
        public const double E = 2.71828182846;
        public const double GoldenRatio = 1.61803398875;

        public static double CircleArea(double radius)
        {
            return Pi * radius * radius;
        }
    }

    public static class SealedClassesAndMethodsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Sealed Classes and Methods Demo ===\n");

            Console.WriteLine("--- Regular Document ---");
            Document doc = new Document("Report", "This is a regular document.");
            doc.Display();
            doc.Save();
            doc.Print();
            Console.WriteLine();

            Console.WriteLine("--- Secure Document (with sealed Save method) ---");
            SecureDocument secureDoc = new SecureDocument("Confidential Report", 
                "This is a secure document.", "AES-256");
            secureDoc.Display();
            secureDoc.Save(); // Sealed method
            Console.WriteLine();

            Console.WriteLine("--- Top Secret Document ---");
            TopSecretDocument topSecretDoc = new TopSecretDocument("Classified Info",
                "This is top secret.", "Military-Grade", "Level 5");
            topSecretDoc.Display();
            topSecretDoc.Save(); // Uses sealed method from SecureDocument
            topSecretDoc.Print();
            Console.WriteLine();

            Console.WriteLine("--- Final Document (sealed class) ---");
            FinalDocument finalDoc = new FinalDocument("Immutable Record",
                "This document's class cannot be inherited.", DateTime.Now);
            finalDoc.Display();
            finalDoc.Save();
            Console.WriteLine();

            Console.WriteLine("--- Math Constants (sealed utility class) ---");
            double radius = 5;
            double area = MathConstants.CircleArea(radius);
            Console.WriteLine($"Circle with radius {radius} has area: {area:F2}");
            Console.WriteLine($"Pi constant: {MathConstants.Pi}");
            Console.WriteLine();

            Console.WriteLine("KEY POINTS:");
            Console.WriteLine("1. SEALED METHOD:");
            Console.WriteLine("   - Prevents further overriding in derived classes");
            Console.WriteLine("   - Must be used with 'override' keyword");
            Console.WriteLine("   - Useful for security-critical implementations");
            Console.WriteLine();
            Console.WriteLine("2. SEALED CLASS:");
            Console.WriteLine("   - Cannot be inherited");
            Console.WriteLine("   - Provides performance benefits (no virtual table lookups)");
            Console.WriteLine("   - Used for: utility classes, security, finalized designs");
            Console.WriteLine("   - Examples from .NET: String, DateTime, Tuple");
            Console.WriteLine();
        }
    }
}
