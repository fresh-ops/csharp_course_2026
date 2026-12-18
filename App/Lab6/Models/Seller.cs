namespace App.Lab6.Models;

public record Seller : IEntity, IRateable
{
    public Guid Id { get; init; }
    public double Rating { get; init; }
    public List<Product> Products { get; init; }
}
