using App.Lab6;
using App.Lab6.Models;

namespace App;

public static class Program
{
    public static void Main()
    {
        var productStorage = new InMemoryStorage<Product>();
        for (var i = 0; i < 3; i++)
        {
            productStorage.Add(new Product
            {
                Id = Guid.NewGuid(),
                Name = $"My Best Product {i}"
            });
        }

        foreach (var product in productStorage.GetAll())
        {
            var retrievedProduct = productStorage.GetById(product.Id);
            Console.WriteLine(retrievedProduct.Name);
        }
    }
}
