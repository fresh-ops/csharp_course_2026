namespace Experiments.Products;

public class ProductClassDiscountTask : ITask
{
    private const decimal Discount = 0.2m;
    private readonly ProductClass[] products;

    public ProductClassDiscountTask(int entitiesCount)
    {
        products = new ProductClass[entitiesCount];

        for (var i = 0; i < entitiesCount; i++)
        {
            products[i] = new ProductClass
            {
                Id = Guid.NewGuid(),
                Name = $"Product {i}",
                Price = i * 120m + 100,
                SellerId = Guid.NewGuid(),
                Brand = "MyBestCompany",
                Rating = i % 5,
                Description = "A long time ago in a galaxy far, far away...",
            };
        }
    }

    public void Run()
    {
        foreach (var product in products)
        {
            product.Price *= 1m - Discount;
        }
    }
}

public class ProductStructDiscountTask : ITask
{
    private const decimal Discount = 0.2m;
    private readonly ProductStruct[] products;

    public ProductStructDiscountTask(int entitiesCount)
    {
        products = new ProductStruct[entitiesCount];

        for (var i = 0; i < entitiesCount; i++)
        {
            products[i] = new ProductStruct
            {
                Id = Guid.NewGuid(),
                Name = $"Product {i}",
                Price = i * 120m + 100,
                SellerId = Guid.NewGuid(),
                Brand = "MyBestCompany",
                Rating = i % 5,
                Description = "A long time ago in a galaxy far, far away...",
            };
        }
    }

    public void Run()
    {
        for (var i = 0; i < products.Length; i++)
        {
            var product = products[i];
            product.Price *= 1m - Discount;
            products[i] = product;
        }
    }
}

public class ProductRecordDiscountTask : ITask
{
    private const decimal Discount = 0.2m;
    private readonly ProductRecord[] products;

    public ProductRecordDiscountTask(int entitiesCount)
    {
        products = new ProductRecord[entitiesCount];

        for (var i = 0; i < entitiesCount; i++)
        {
            products[i] = new ProductRecord
            {
                Id = Guid.NewGuid(),
                Name = $"Product {i}",
                Price = i * 120m + 100,
                SellerId = Guid.NewGuid(),
                Brand = "MyBestCompany",
                Rating = i % 5,
                Description = "A long time ago in a galaxy far, far away...",
            };
        }
    }

    public void Run()
    {
        for (var i = 0; i < products.Length; i++)
        {
            var newPrice = products[i].Price * (1m - Discount);
            products[i] = products[i] with { Price = newPrice };
        }
    }
}

public class ProductRecordStructDiscountTask : ITask
{
    private const decimal Discount = 0.2m;
    private readonly ProductRecordStruct[] products;

    public ProductRecordStructDiscountTask(int entitiesCount)
    {
        products = new ProductRecordStruct[entitiesCount];

        for (var i = 0; i < entitiesCount; i++)
        {
            products[i] = new ProductRecordStruct
            {
                Id = Guid.NewGuid(),
                Name = $"Product {i}",
                Price = i * 120m + 100,
                SellerId = Guid.NewGuid(),
                Brand = "MyBestCompany",
                Rating = i % 5,
                Description = "A long time ago in a galaxy far, far away...",
            };
        }
    }

    public void Run()
    {
        for (var i = 0; i < products.Length; i++)
        {
            var newPrice = products[i].Price * (1m - Discount);
            products[i] = products[i] with { Price = newPrice };
        }
    }
}
