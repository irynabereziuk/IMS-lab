using IMS.Domain.Entities;

namespace IMS.Factories;

public interface IProductFactory
{
    Product Create(string name);
}

