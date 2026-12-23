namespace Experiments.Products;

public class ProductClassEqualityTask : ITask
{
    private readonly ProductClass[] products;
    private readonly HashSet<ProductClass> productsSet;

    public ProductClassEqualityTask(int entitiesCount)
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

        productsSet = new HashSet<ProductClass>(products);
    }

    public void Run()
    {
        for (var i = 0; i < 50_000; i++)
        {
            var product = products[Random.Shared.Next(products.Length)];
            productsSet.Contains(product);
        }
    }
}

public class ProductStructEqualityTask : ITask
{
    private readonly ProductStruct[] products;
    private readonly HashSet<ProductStruct> productsSet;

    public ProductStructEqualityTask(int entitiesCount)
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

        productsSet = new HashSet<ProductStruct>(products);
    }

    public void Run()
    {
        for (var i = 0; i < 50_000; i++)
        {
            var product = products[Random.Shared.Next(products.Length)];
            productsSet.Contains(product);
        }
    }
}

public class ProductRecordEqualityTask : ITask
{
    private readonly ProductRecord[] products;
    private readonly HashSet<ProductRecord> productsSet;

    public ProductRecordEqualityTask(int entitiesCount)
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

        productsSet = new HashSet<ProductRecord>(products);
    }

    public void Run()
    {
        for (var i = 0; i < 50_000; i++)
        {
            var product = products[Random.Shared.Next(products.Length)];
            productsSet.Contains(product);
        }
    }
}

public class ProductRecordStructEqualityTask : ITask
{
    private readonly ProductRecordStruct[] products;
    private readonly HashSet<ProductRecordStruct> productsSet;

    public ProductRecordStructEqualityTask(int entitiesCount)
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

        productsSet = new HashSet<ProductRecordStruct>(products);
    }

    public void Run()
    {
        for (var i = 0; i < 50_000; i++)
        {
            var product = products[Random.Shared.Next(products.Length)];
            productsSet.Contains(product);
        }
    }
}
