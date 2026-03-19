using System;


public interface IBeverage
{
    string GetDescription();
    double Cost();
}

public class Espresso : IBeverage
{
    public string GetDescription() => "Espresso";
    public double Cost() => 500;
}

public class Tea : IBeverage
{
    public string GetDescription() => "Tea";
    public double Cost() => 300;
}

public class Latte : IBeverage
{
    public string GetDescription() => "Latte";
    public double Cost() => 700;
}

public abstract class BeverageDecorator : IBeverage
{
    protected IBeverage beverage;

    public BeverageDecorator(IBeverage beverage)
    {
        this.beverage = beverage;
    }

    public virtual string GetDescription() => beverage.GetDescription();
    public virtual double Cost() => beverage.Cost();
}

public class Milk : BeverageDecorator
{
    public Milk(IBeverage beverage) : base(beverage) { }

    public override string GetDescription() => beverage.GetDescription() + ", Milk";
    public override double Cost() => beverage.Cost() + 100;
}

public class Sugar : BeverageDecorator
{
    public Sugar(IBeverage beverage) : base(beverage) { }

    public override string GetDescription() => beverage.GetDescription() + ", Sugar";
    public override double Cost() => beverage.Cost() + 50;
}

public class WhippedCream : BeverageDecorator
{
    public WhippedCream(IBeverage beverage) : base(beverage) { }

    public override string GetDescription() => beverage.GetDescription() + ", Cream";
    public override double Cost() => beverage.Cost() + 150;
}


public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class PayPalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Оплата через PayPal: {amount} тг");
    }
}

public class StripePaymentService
{
    public void MakeTransaction(double totalAmount)
    {
        Console.WriteLine($"Stripe обработал платеж: {totalAmount} тг");
    }
}

public class StripePaymentAdapter : IPaymentProcessor
{
    private StripePaymentService stripe = new StripePaymentService();

    public void ProcessPayment(double amount)
    {
        stripe.MakeTransaction(amount);
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== КАФЕ ===");

        IBeverage drink1 = new Espresso();
        drink1 = new Milk(drink1);
        drink1 = new Sugar(drink1);

        Console.WriteLine(drink1.GetDescription());
        Console.WriteLine("Цена: " + drink1.Cost());

        IBeverage drink2 = new Latte();
        drink2 = new WhippedCream(drink2);
        drink2 = new Milk(drink2);

        Console.WriteLine(drink2.GetDescription());
        Console.WriteLine("Цена: " + drink2.Cost());

        Console.WriteLine("\n=== ОПЛАТА ===");

        IPaymentProcessor paypal = new PayPalPaymentProcessor();
        paypal.ProcessPayment(1000);

        IPaymentProcessor stripe = new StripePaymentAdapter();
        stripe.ProcessPayment(2000);
    }
}