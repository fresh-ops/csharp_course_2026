using App.Lab6;
using App.Lab6.Models;

namespace App;

public static class Program
{
    public static void Main()
    {
        var products = new List<Product>();
        for (var i = 0; i < 5; i++)
        {
            products.Add(new Product
            {
                Id = Guid.NewGuid(),
                Rating = Random.Shared.NextDouble() * 5.0,
                Name = $"My Best Product {i}"
            });
        }

        foreach (var product in GetTopRated(products, 3))
        {
            Console.WriteLine(product);
        }

        var sellers = new List<Seller>();
        for (var i = 0; i < 5; i++)
        {
            sellers.Add(new Seller
            {
                Id = Guid.NewGuid(),
                Rating = Random.Shared.NextDouble() * 5.0,
                Products = new(products[i..])
            });
        }

        foreach (var seller in GetTopRated(sellers, 2))
        {
            Console.WriteLine(seller);
        }
    }

    private static List<T> GetTopRated<T>(IEnumerable<T> items, int count) where T : IRateable
    {
        var result = new List<T>(count);

        foreach (var item in items)
        {
            var insertPosition = 0;
            while (insertPosition < result.Count
                    && result[insertPosition].Rating >= item.Rating)
            {
                insertPosition++;
            }

            if (insertPosition >= count) continue;
            if (result.Count == count)
            {
                result.RemoveAt(count - 1);
            }

            result.Insert(insertPosition, item);
        }

        return result;
    }
}
