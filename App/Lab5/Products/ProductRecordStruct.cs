namespace Experiments.Products;

public record struct ProductRecordStruct
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Price { get; init; }
    public Guid SellerId { get; init; }
    public string Brand { get; init; }
    public double Rating { get; init; }
    public string Description { get; init; }
}
