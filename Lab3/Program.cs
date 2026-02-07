using System;
using System.Collections.Generic;

//SRP 
class Order
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}

class OrderPriceCalculator
{
    public double CalculateTotalPrice(Order order)
    {
        return order.Quantity * order.Price * 0.9;
    }
}

class PaymentProcessor
{
    public void ProcessPayment(string paymentDetails)
    {
        Console.WriteLine("Payment processed: " + paymentDetails);
    }
}

//OCP
class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }
}

interface ISalaryCalculator
{
    double CalculateSalary(Employee employee);
}

class PermanentSalaryCalculator : ISalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 1.2;
    }
}

//ISP
interface IPrinter
{
    void Print(string content);
}

interface IScanner
{
    void Scan(string content);
}

class BasicPrinter : IPrinter
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }
}

//DIP
interface IMessageSender
{
    void Send(string message);
}

class EmailSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine("Email sent: " + message);
    }
}

class NotificationService
{
    private readonly IMessageSender sender;

    public NotificationService(IMessageSender sender)
    {
        this.sender = sender;
    }

    public void SendNotification(string message)
    {
        sender.Send(message);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // SRP
        Order order = new Order
        {
            ProductName = "Phone",
            Quantity = 1,
            Price = 1000
        };

        OrderPriceCalculator calculator = new OrderPriceCalculator();
        Console.WriteLine("Total price: " + calculator.CalculateTotalPrice(order));

        // ISP
        IPrinter printer = new BasicPrinter();
        printer.Print("New phone");

        // DIP
        IMessageSender sender = new EmailSender();
        NotificationService notificationService = new NotificationService(sender);
        notificationService.SendNotification("Order confirmed");
    }
}
