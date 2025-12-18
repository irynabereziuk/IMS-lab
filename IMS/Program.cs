using System.Text;
using IMS.Application.Services;
using IMS.UI;
using IMS.Factories;
using IMS.Domain.Entities;
using IMS.Infrastructure.Logging;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
var logger = new NLogLogger(); 
var ui = new ConsoleUI();

var validation = new ValidationService();
var processor = new OrderProcessingService(validation, logger);
var receiver = new ReceivingService(logger);

var foodFactory = new FoodProductFactory();
var electronicsFactory = new ElectronicsProductFactory();

var supplier = new Supplier(1, "Metro", "metro@gmail.com");

Console.WriteLine("\n------------- СЦЕНАРІЙ 1: УСПІШНИЙ -------------");

var milk = foodFactory.Create("Milk");
var order1 = new PurchaseOrder(1, supplier, milk, 50);

processor.Process(order1);
receiver.Receive(order1, new WarehouseLocation("A1", 100));
ui.ShowOrderStatus(order1);

Console.WriteLine("\n------------- СЦЕНАРІЙ 2: ПОМИЛКА -------------");

var brokenOrder = new PurchaseOrder(2, supplier, milk, -20);
if (!processor.Process(brokenOrder))
{
    ui.ShowOrderStatus(brokenOrder);
}

Console.WriteLine("\n------------- СЦЕНАРІЙ 3: ІНША ФАБРИКА (Laptop) -------------");

var laptop = electronicsFactory.Create("Laptop");
var order3 = new PurchaseOrder(3, supplier, laptop, 10);

processor.Process(order3);
receiver.Receive(order3, new WarehouseLocation("B1", 20));
ui.ShowOrderStatus(order3);