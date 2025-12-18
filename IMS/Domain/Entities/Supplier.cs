using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Domain.Entities;

public class Supplier
{
    public int Id { get; }
    public string Name { get; }
    public string Contact { get; }

    public Supplier(int id, string name, string contact)
    {
        Id = id;
        Name = name;
        Contact = contact;
    }
}