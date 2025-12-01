namespace Calculator;

public record Entry(string Id, string Address, decimal Latitude, decimal Longitude);

public interface IStore
{
    Task Add(Entry entry);
    Task Remove(string id);
    Task<IEnumerable<Entry>> List();
}