using System;

namespace CafeDecoratorApp
{
    public interface IBeverage
    {
        double GetCost();
        string GetDescription();
    }

    public class Coffee : IBeverage
    {
        public double GetCost() => 50.0;
        public string GetDescription() => "Coffee";
    }

    
    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage beverage;
        public BeverageDecorator(IBeverage beverage) => this.beverage = beverage;

        public virtual double GetCost() => beverage.GetCost();
        public virtual string GetDescription() => beverage.GetDescription();
    }

    public class MilkDecorator : BeverageDecorator
    {
        public MilkDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 10.0;
        public override string GetDescription() => base.GetDescription() + ", Milk";
    }

    
    public class SugarDecorator : BeverageDecorator
    {
        public SugarDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 5.0;
        public override string GetDescription() => base.GetDescription() + ", Sugar";
    }

    
    public class ChocolateDecorator : BeverageDecorator
    {
        public ChocolateDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 15.0;
        public override string GetDescription() => base.GetDescription() + ", Chocolate";
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBeverage drink = new Coffee();
            Console.WriteLine($"{drink.GetDescription()} : {drink.GetCost()}");

            drink = new MilkDecorator(drink);
            Console.WriteLine($"{drink.GetDescription()} : {drink.GetCost()}");

            drink = new SugarDecorator(drink);
            Console.WriteLine($"{drink.GetDescription()} : {drink.GetCost()}");

            drink = new ChocolateDecorator(drink);
            Console.WriteLine($"{drink.GetDescription()} : {drink.GetCost()}");
        }
    }
}
