namespace App.Lab6;

public class InMemoryStorage<T> where T : IEntity
{
    private Dictionary<Guid, T> items = new();

    public void Add(T entity)
    {
        items[entity.Id] = entity;
    }

    public T GetById(Guid id) => items.GetValueOrDefault(id);

    public IReadOnlyCollection<T> GetAll() => items.Values;
}
