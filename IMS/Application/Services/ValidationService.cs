using IMS.Domain.Entities;

namespace IMS.Application.Services;

public class ValidationService
{
    public bool Validate(PurchaseOrder order)
    {
        if (order.Supplier == null) return false;
        if (order.Product == null) return false;
        if (order.Quantity <= 0) return false;

        return true;
    }
}