using App.Lab6;
using App.Lab6.Models;

namespace AppTests.Lab6;

public class InMemoryStorageTests
{
    [Test]
    public static void Add_ShouldPutEntityInStorage()
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Test Product",
        };

        var storage = new InMemoryStorage<Product>();

        storage.Add(product);
        var retrievedProduct = storage.GetById(product.Id);

        Assert.That(retrievedProduct, Is.EqualTo(product));
    }
}
