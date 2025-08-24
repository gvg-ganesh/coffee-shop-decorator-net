using System;

namespace CoffeeShopDecorator
{
    //core component interface
    public interface ICoffee
    {
        string GetDescription();
        double Cost();
    }

    // Concrete Component
    public class SimpleCoffee : ICoffee
    {
        public string GetDescription()
        {
            return "Simple Coffee";
        }

        public double Cost()
        {
            return 5.0; // normal cost of a simple coffee
        }
    }

    // Abstract Decorator
    public abstract class CoffeeDecorator : ICoffee
    {
        protected ICoffee _coffee;

        public CoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee ?? throw new ArgumentNullException(nameof(coffee));
        }

        public virtual string GetDescription()
        {
            return _coffee.GetDescription();
        }

        public virtual double Cost()
        {
            return _coffee.Cost();
        }
    }

    // Concrete Decorator: Adds Milk to the coffee
    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription()
        {
            return _coffee.GetDescription() + ", Milk";
        }

        public override double Cost()
        {
            return _coffee.Cost() + 1.5;
        }
    }

    // Concrete Decorator: Adds Sugar to the coffee
    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription()
        {
            return _coffee.GetDescription() + ", Sugar";
        }

        public override double Cost()
        {
            return _coffee.Cost() + 0.5;
        }
    }

    // Concrete Decorator: Adds Whipped Cream to the coffee
    public class WhippedCreamDecorator : CoffeeDecorator
    {
        public WhippedCreamDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription()
        {
            return _coffee.GetDescription() + ", Whipped Cream";
        }

        public override double Cost()
        {
            return _coffee.Cost() + 2.0;
        }
    }

    // Main program 
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Coffee Shop Decorator Pattern Demo");
            Console.WriteLine("===================================");

            // 1. Order
            ICoffee coffee = new SimpleCoffee();
            PrintCoffeeDetails("Simple Coffee", coffee);

            // 2. with Milk
            coffee = new MilkDecorator(coffee);
            PrintCoffeeDetails("Coffee with Milk", coffee);

            // 3. with Sugar
            coffee = new SugarDecorator(coffee);
            PrintCoffeeDetails("Coffee with Milk and Sugar", coffee);

            // 4. Create a complex order in one go
            ICoffee specialCoffee = new WhippedCreamDecorator(
                new SugarDecorator(
                    new MilkDecorator(
                        new SimpleCoffee())));
            PrintCoffeeDetails("Special Coffee (Milk, Sugar, Whipped Cream)", specialCoffee);

            // 5. various combinations
            Console.WriteLine("\nVarious Coffee Combinations:");
            Console.WriteLine("----------------------------");

            var combinations = new (string Name, ICoffee Coffee)[]{
                ("Black Coffee", new SimpleCoffee()),
                ("Coffee with Sugar", new SugarDecorator(new SimpleCoffee())),
                ("Coffee with Milk", new MilkDecorator(new SimpleCoffee())),
                ("Sweet Milky Coffee", new MilkDecorator(new SugarDecorator(new SimpleCoffee()))),
                ("Deluxe Coffee", new WhippedCreamDecorator(new MilkDecorator(new SimpleCoffee())))
            };

            foreach (var combo in combinations){
                PrintCoffeeDetails(combo.Name, combo.Coffee);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        private static void PrintCoffeeDetails(string name, ICoffee coffee)
        {
            Console.WriteLine($"{name,-35} | Description: {coffee.GetDescription(),-30} | Cost: ${coffee.Cost():F2}");
        }
    }
}