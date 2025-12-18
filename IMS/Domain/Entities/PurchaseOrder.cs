using IMS.Domain.State;

namespace IMS.Domain.Entities;

public class PurchaseOrder
{
    public int Id { get; }
    public Supplier Supplier { get; }
    public Product Product { get; }
    public int Quantity { get; }
    public OrderState State { get; private set; }

    public PurchaseOrder(int id, Supplier supplier, Product product, int quantity)
    {
        Id = id;
        Supplier = supplier;
        Product = product;
        Quantity = quantity;

        State = new CreatedState();
    }

    public void NextState()
    {
        State = State.Next();
    }

    public void Reject()
    {
        State = new RejectedState();
    }
}