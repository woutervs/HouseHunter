using Cocona;

namespace Calculator;

public class HuntCommands
{
    private readonly RouteHelper routeHelper;
    private readonly IStore store;

    public HuntCommands(RouteHelper routeHelper, IStore store)
    {
        this.routeHelper = routeHelper;
        this.store = store;
    }

    [PrimaryCommand]
    public async Task Hunt([Argument] string address)
    {
        var entries = (await store.List()).ToList();
        if (!entries.Any())
        {
            Console.WriteLine("Set some locations first!");
            return;
        }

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
                var locations = new List<List<decimal>>
                    { new() { selectedFeature.Geometry.Longitude, selectedFeature.Geometry.Latitude } };
                locations.AddRange(entries.Select(x => new List<decimal> { x.Longitude, x.Latitude }).ToList());
                var data = await routeHelper.GetRoutes(locations);
                if (data == null) return;
                Console.WriteLine($"From {selectedFeature.Properties.Name}");
                for (var i = 0; i < entries.Count; i++)
                {
                    Console.WriteLine($"To {entries[i].Id} will take {TimeSpan.FromSeconds(data.Durations[0][i]):mm} minutes for {data.Distances[0][i]} km's");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice, skipping");
            }
        }
    }
}