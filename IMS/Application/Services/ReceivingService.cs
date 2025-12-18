using IMS.Application.Interfaces;
using IMS.Domain.Entities;

namespace IMS.Application.Services;

public class ReceivingService
{
    private readonly ILogger _logger;

    public ReceivingService(ILogger logger)
    {
        _logger = logger;
    }

    public void Receive(PurchaseOrder order, WarehouseLocation loc)
    {
        _logger.Info("Почато приймання товару");

        if (!loc.CanPlace(order.Quantity))
            throw new Exception("Немає місця на складі");

        loc.Place(order.Quantity);

        order.NextState();
        order.NextState();

        _logger.Info("Замовлення виконано");
    }
}