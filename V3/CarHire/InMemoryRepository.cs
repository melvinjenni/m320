namespace CarHire;

public class InMemoryRepository<T> : IRepository<T> where T : IRentable
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);
    public T? GetById(int id) => _items.FirstOrDefault(i => i.Id == id);
    public IReadOnlyList<T> GetAll() => _items;
}
