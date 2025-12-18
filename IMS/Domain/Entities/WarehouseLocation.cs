using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Domain.Entities;

public class WarehouseLocation
{
    public string Name { get; }
    public int Capacity { get; }
    public int CurrentLoad { get; private set; }

    public WarehouseLocation(string name, int capacity)
    {
        Name = name;
        Capacity = capacity;
    }

    public bool CanPlace(int q) => CurrentLoad + q <= Capacity;

    public void Place(int q)
    {
        if (!CanPlace(q))
            throw new Exception("Недостатньо місця на складі.");

        CurrentLoad += q;
    }
}