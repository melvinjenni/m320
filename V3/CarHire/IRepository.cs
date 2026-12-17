namespace CarHire;

/// <summary>Stores and retrieves objects.</summary>
public interface IRepository<T>
{
    void Add(T item);
    T? GetById(int id);
    IReadOnlyList<T> GetAll();
}
