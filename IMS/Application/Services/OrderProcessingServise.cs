using IMS.Application.Interfaces;
using IMS.Domain.Entities;

namespace IMS.Application.Services;

public class OrderProcessingService
{
    private readonly ValidationService _validation;
    private readonly ILogger _logger;

    public OrderProcessingService(ValidationService validation, ILogger logger)
    {
        _validation = validation;
        _logger = logger;
    }

    public bool Process(PurchaseOrder order)
    {
        _logger.Info("Створено замовлення");

        if (!_validation.Validate(order))
        {
            order.Reject();
            _logger.Warn("Замовлення відхилене");
            return false;
        }

        order.NextState();
        _logger.Info("Замовлення валідне");

        order.NextState();
        _logger.Info("Замовлення відправлено на склад");

        return true;
    }
}