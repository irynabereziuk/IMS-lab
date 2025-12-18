using IMS.Domain.Entities;

namespace IMS.Factories;

public class ElectronicsProductFactory : IProductFactory
{
    public Product Create(string name)
        => new Product(2, name, "Electronics");
}