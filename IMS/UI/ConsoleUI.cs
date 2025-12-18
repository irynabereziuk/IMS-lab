using IMS.Domain.Entities;
using IMS.Application.Services;

namespace IMS.UI;

public class ConsoleUI
{
    public void ShowOrderStatus(PurchaseOrder order)
    {
        Console.WriteLine($"Замовлення #{order.Id}: Стан = {order.State.Name}");
    }
}