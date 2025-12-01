using Cocona;

namespace Calculator;

public class LocationsCommands
{
    private readonly RouteHelper routeHelper;
    private readonly IStore store;

    public LocationsCommands(RouteHelper routeHelper, IStore store)
    {
        this.routeHelper = routeHelper;
        this.store = store;
    }

    [PrimaryCommand]
    public async Task List()
    {
        foreach (var entry in await store.List())
        {
            Console.WriteLine(entry);
        }
    }

    [Command("add")]
    public async Task Add([Argument] string address, [Option("name", ['n'])] string? name)
    {
        var result = await routeHelper.ConvertAddressToGeoLocation(address);
        if (result != null)
        {
            var id = 0;
            foreach (var feature in result.Features)
            {
                Console.WriteLine($"{id}: {feature.Properties.Name}");
                id++;
            }

            var choice = Console.ReadLine();
            if (int.TryParse(choice, out var iChoice))
            {
                var selectedFeature = result.Features[iChoice];
                var entry = new Entry(name ?? selectedFeature.Properties.Name, selectedFeature.Properties.Name,
                    selectedFeature.Geometry.Latitude, selectedFeature.Geometry.Longitude);
                await store.Add(entry);
                Console.WriteLine($"Entry was added: {entry}");
            }
            else
            {
                Console.WriteLine("Invalid choice, skipping");
            }
        }
    }

    [Command("remove")]
    public async Task Remove([Argument] string name)
    {
        await store.Remove(name);
    }
}