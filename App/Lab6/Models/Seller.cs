namespace App.Lab6.Models;

public record Seller : IEntity
{
    public Guid Id { get; init; }
    public List<Product> Products { get; init; }
}
