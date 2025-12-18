using IMS.Domain.Entities;

namespace IMS.Factories;

public class FoodProductFactory : IProductFactory
{
    public Product Create(string name)
        => new Product(1, name, "Food");
}