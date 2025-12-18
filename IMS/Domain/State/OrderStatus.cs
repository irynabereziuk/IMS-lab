using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Domain.State;

public abstract class OrderState
{
    public abstract string Name { get; }
    public abstract OrderState Next();
}

public class CreatedState : OrderState
{
    public override string Name => "Created";
    public override OrderState Next() => new ValidatedState();
}

public class ValidatedState : OrderState
{
    public override string Name => "Validated";
    public override OrderState Next() => new SentToWarehouseState();
}

public class SentToWarehouseState : OrderState
{
    public override string Name => "SentToWarehouse";
    public override OrderState Next() => new ReceivingState();
}

public class ReceivingState : OrderState
{
    public override string Name => "Receiving";
    public override OrderState Next() => new CompletedState();
}

public class CompletedState : OrderState
{
    public override string Name => "Completed";
    public override OrderState Next() => this;
}

public class RejectedState : OrderState
{
    public override string Name => "Rejected";
    public override OrderState Next() => this;
}