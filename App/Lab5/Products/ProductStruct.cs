namespace Experiments.Products;

public struct ProductStruct
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public Guid SellerId { get; set; }
    public string Brand { get; set; }
    public double Rating { get; set; }
    public string Description { get; set; }
}
