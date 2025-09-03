
// Amir Moeini Rad
// September 2025
// Help from ChatGPT

// Main Concept: Records in C#

namespace Records
{
    // (1)
    // An immutable record type for a person.
    // If the 'class' keyword is omitted, it defaults to a record class (a reference type).
    // If the 'struct' keyword is used instead, it defines a record struct (a value type).
    // Positional record (primary constructor, immutable by default).
    public record class ImmutablePerson(string FirstName, string LastName);


    //------------------------------------------------------------


    // (2)
    // Records are immutable by default.
    // But you can define mutable properties if needed.
    public record MutablePerson
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }


    class Program
    {
        static void Main()
        {
            Console.WriteLine("-----------------------");
            Console.WriteLine("Record Types in C#.NET.");
            Console.WriteLine("-----------------------\n");


            //------------------------------------------------------------


            // Creating instances of the 'Person' record
            var person1 = new ImmutablePerson("Alice", "Smith");
            var person2 = new ImmutablePerson("Alice", "Smith");
            var person3 = new ImmutablePerson("Bob", "Jones");


            Console.WriteLine($"Person 1: {person1}");             // Prints: Person { FirstName = Alice, LastName = Smith }
            Console.WriteLine($"Person 2: {person2}");
            Console.WriteLine($"Person 3: {person3}\n");


            Console.WriteLine($"Person 1 == Person 2: {person1 == person2}");    // True (value equality)
            Console.WriteLine($"Person 1 == Person 3: {person1 == person3}\n");  // False


            // Copy with modification
            // The 'with' keyword creates a copy of the record with specified modifications
            // person1.LastName = "Johnson"; // This line will cause a compile-time error because records are immutable by default.
            var person4 = person1 with { LastName = "Johnson" };
            Console.WriteLine($"Person 4: {person4}");             // Person { FirstName = Alice, LastName = Johnson }


            //------------------------------------------------------------


            Console.WriteLine("\n-------------------------");

            
            // Demonstrating mutable record
            var person5 = new MutablePerson { FirstName = "Charlie", LastName = "Brown" };
            Console.WriteLine($"\nMutable Person 5: {person5.FirstName} {person5.LastName}");
            person5.LastName = "Green"; // Modifying the LastName property
            Console.WriteLine($"After modification, Person 5: {person5.FirstName} {person5.LastName}");


            //------------------------------------------------------------


            /* 
            
            So, the main difference between a class/struct and a record in C# is that
            records are designed for IMMUTABILITY and VALUE-BASED EQUALITY.
             
            */


            Console.WriteLine("\nDone.");
        }
    }
}
