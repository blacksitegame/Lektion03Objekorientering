namespace Lektion03Objekorientering;

public class MedarbejderListe<TKey> where TKey : notnull
{
    private readonly Dictionary<TKey, IHarAdresse> _collection = new Dictionary<TKey, IHarAdresse>();

    public void AddElement(TKey key, IHarAdresse element)
    {
        if (_collection.ContainsKey(key))
        {
            throw new ArgumentException("Element with the same key already exists.");
        }
        _collection.Add(key, element);
    }

    public IHarAdresse? GetElement(TKey key)
    {
        if (_collection.TryGetValue(key, out var element))
        {
            return element;
        }
        return null;
    }

    public int Size()
    {
        return _collection.Count;
    }
}