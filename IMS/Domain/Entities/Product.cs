using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Category { get; private set; }

    public Product(int id, string name, string category)
    {
        Id = id;
        Name = name;
        Category = category;
    }
}