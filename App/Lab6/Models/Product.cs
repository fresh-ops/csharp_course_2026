namespace App.Lab6.Models;

public record Product : IEntity, IRateable
{
    public Guid Id { get; init; }
    public double Rating { get; init; }
    public string Name { get; init; }
}
