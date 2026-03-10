using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_NET_26_OOP_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Q1
            //Q1 : What is abstraction in OOP? How is it different from encapsulation? Give a real-world example (not from the session) that shows the difference between the two.
            //A1 : Abstraction means hiding complexity , showing only what an object does, not how it does it.
            //   - Encapsulation means hiding data , bundling data and methods together and restricting direct access to internal state using access modifiers.
            //   - Real-world example :
            //   => Abstraction = we use a TV remote without knowing its circuit board (hiding complexity).
            //   => Encapsulation = The TV's wiring is locked inside the casing so we can't accidentally touch it (hiding &protecting data).
            #endregion

            #region Q2
            //Q2 : What is the difference between an abstract class and an interface? Give at least four differences. When would you choose one over the other?
            /*A2 : - Abstract Class =>
             *      Inheritance :Single only
             *      Implementation :Can have full, partial, or no impl
             *      Relationship :"Is-a" (Dog is an Animal)
             *      Constructors : Yes 
             *      Fields / State : Yes
                   - Interface =>
             *      Inheritance :Multiple allowed
             *      Implementation :No impl (C# 8+ allows defaults)
             *      Relationship :"Can-do" (Duck can fly)
             *      Constructors : No 
             *      Fields / State :  No (constants only)
                   - Choose Abstract Class when
             *     1. Classes share common state and behavior
             *     2. we want to provide a base template (Template Method Pattern)
                   -  Choose Interface when
             *     1. 1. Unrelated classes need a shared capability
             *     2. You want to support multiple bahviors on one class
             *     3. We are defining a CONTRACT for dependency injection

             */
            #endregion

            #region Q3
            //Q3 : Look at the following code and answer the questions below:
            /*
            public abstract class Appliance
            {
                public string Brand { get; set; }

                protected Appliance(string brand) { Brand = brand; }

                public abstract double PowerConsumption();

                public virtual string Status() => "Standby";

                public string Label() => $"{Brand} - {PowerConsumption()}W";
            }

            public class WashingMachine : Appliance
            {
                public WashingMachine(string brand) : base(brand) { }
                public override double PowerConsumption() => 500;
                public override string Status() => "Washing";
            }
            public class Toaster : Appliance
            {
                public Toaster(string brand) : base(brand) { }
                public override double PowerConsumption() => 800;
            }
            */
            // a) Can you write: Appliance a = new Appliance("LG"); ? Why or why not?
            // a) => No , compiler error , Cannot create an instance of the abstract class 'Appliance'
            // b) What is the difference between the three methods: PowerConsumption(), Status(), and Label()? Why did the designer make each one abstract, virtual, or concrete?
            // b) => - PowerConsumption() is abstract because there's no  default , every appliance has a completely different wattage, so every subclass is forced to provide its own value implementation.
            //       - Status() is virtual because "Standby" is a reasonable default for most appliances, but subclasses can optionally override it if they have a more meaningful state.
            //       - Label() is concrete because the format "Brand - XW" should be identical and locked across all appliances, no subclass should ever change how a label looks.
            // c) If you call Status() on a Toaster object, what will it return? Why?
            // c) => It returns "Standby" because Toaster never overrode Status().so it inherit the virtual default in Appliance.
            #endregion

            #region Q4
            //Q4 : Look at the following code and answer the questions below:
            /*
                // File: Calculator.cs
                public partial class Calculator
                {
                    public double LastResult { get; private set; }
                    partial void OnCalculated(double result);

                    public double Add(double a, double b)
                    {
                        LastResult = a + b;
                        OnCalculated(LastResult);
                        return LastResult;
                    }
                }

                // File: Calculator.Logging.cs
                public partial class Calculator
                {
                    partial void OnCalculated(double result)
                    {
                        Console.WriteLine($"Log: result = {result}");
                    }
                }

                // File: DoubleExtensions.cs
                public static class DoubleExtensions
                {
                    public static string ToCurrency(this double value)
                        => $"${value:F2}";
                }
             */
            //a) What is a partial class? Why would a developer split Calculator into two files?
            //a) => A partial class splits one class across multiple files using the partial keyword, the compiler merges them into a single class at build time.
            //  A developer would split Calculator this way to separate concerns: one file holds the core logic, another handles logging. This keeps files clean, focused, and easier to maintain, especially useful when working in teams or with auto-generated code.
            //b) What is a partial method? What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted — will the code still compile? Why?
            //b) => A partial method is a method declared in one partial file and optionally implemented in another.
            //If the implementation in Calculator.Logging.cs is deleted : yes, the code still compiles. The compiler simply removes the OnCalculated(LastResult) call silently.
            //c) What is an extension method? What are the three rules for writing one?
            //c) => An extension method lets us add new methods to an existing type without modifying it.
            //The three rules are: Must be in a static class, The method itself must be static, The first parameter must use the this keyword followed by the type being extended .
            //d) What will the following code print?
            //d) => Log: result = 20
            //   => $20.00 

            #endregion
            #endregion

            #region Part 02 : Practical (Extending the Movie Ticket Booking System)
            Cinema cinema = new Cinema("CineMax", "Sony 4K");
            cinema.OpenCinema();

            // Ticket t = new Ticket("Test", 100);  // ERROR: Cannot create instance of abstract type 'Ticket'
            // (a) Abstract class => compiler prevents plain Ticket instantiation
            Console.WriteLine("\n // Ticket t = new Ticket(\"Test\", 100);  // ERROR: Cannot create instance of abstract type 'Ticket'");

            StandardTicket standard = new StandardTicket("Inception", 80m, "A5");
            VIPTicket vip = new VIPTicket("Avengers", 200m, true);
            IMAXTicket imax = new IMAXTicket("Dune", 100m, true);  // 100 + 30 (3D) = 130

            standard.Book();
            vip.Book();
            imax.Book();

            cinema.AddTicket(standard);
            cinema.AddTicket(vip);
            cinema.AddTicket(imax);

            cinema.PrintAllTickets();

            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");
            Ticket[] tickets = { standard, vip, imax };

            foreach (Ticket t in tickets)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.FinalPrice():F2}");
            }

            Console.WriteLine("\n--- Extension Method: Receipt ---");
            Console.WriteLine(vip.ToReceipt());      

            Console.WriteLine("\n--- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {tickets.TotalRevenue():F2}\n");  

            cinema.CloseCinema();
            #endregion

        }
    }
}
