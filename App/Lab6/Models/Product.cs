namespace App.Lab6.Models;

public record Product : IEntity
{
    public Guid Id { get; init; }
    public string Name { get; init; }
}
