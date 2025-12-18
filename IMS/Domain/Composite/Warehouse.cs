using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Domain.Composite;

public class Warehouse : IWarehouseComponent
{
    private readonly List<IWarehouseComponent> children = new();
    public string Name { get; }

    public Warehouse(string name)
    {
        Name = name;
    }

    public void Add(IWarehouseComponent component)
    {
        children.Add(component);
    }

    public void Display()
    {
        Console.WriteLine("Склад: " + Name);
        foreach (var c in children) c.Display();
    }
}