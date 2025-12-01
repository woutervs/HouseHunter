using System.Text.Json;

namespace Calculator;

public class LocalFileStore : IStore
{
    private const string File = "locations.json";

    private static IEnumerable<Entry> LoadFromFile()
    {
        var fi = new FileInfo(File);
        if (fi.Exists)
        {
            using var fs = fi.OpenRead();
            return JsonSerializer.Deserialize<List<Entry>>(fs) ?? Enumerable.Empty<Entry>();
        }

        return Enumerable.Empty<Entry>();
    }

    private static void SaveToFile(IEnumerable<Entry> entries)
    {
        var fi = new FileInfo(File);
        using var fs = new FileStream(fi.FullName, FileMode.Create);
        JsonSerializer.Serialize(fs, entries);
    }
    
    public Task Add(Entry entry)
    {
        var currentEntries = LoadFromFile().ToList();
        currentEntries.Add(entry);
        SaveToFile(currentEntries);
        return Task.CompletedTask;
    }

    public Task Remove(string id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Entry>> List()
    {
        return Task.FromResult(LoadFromFile());
    }
}