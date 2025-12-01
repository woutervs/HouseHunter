using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Calculator;

public record AddressToGeoLocationResult(List<Feature> Features);

public record Feature(Geometry Geometry, Properties Properties);

public record Geometry(List<decimal> Coordinates)
{
    public decimal Longitude => Coordinates[0];
    public decimal Latitude => Coordinates[1];
}

public record Properties(string Name);

public class RouteHelperOptions
{
    public required string ApiKey { get; set; }
}

public class RouteHelper
{
    private readonly string apiKey;
    private readonly HttpClient httpClient;

    public RouteHelper(HttpClient httpClient, IOptions<RouteHelperOptions> options)
    {
        this.httpClient = httpClient;
        apiKey = options.Value.ApiKey;
    }

    public async Task<AddressToGeoLocationResult?> ConvertAddressToGeoLocation(string address)
    {
        var uri = QueryHelpers.AddQueryString("geocode/search",
            new Dictionary<string, string?> { { "text", address }, { "api_key", apiKey } });
        var request = new HttpRequestMessage(HttpMethod.Get, uri);
        var response = await httpClient.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadFromJsonAsync<AddressToGeoLocationResult>();
            return content;
        }

        Console.WriteLine("Could not find geolocation for address");
        return null;
    }

    public record FetchMatrixQuery(
        List<List<decimal>> Locations,
        List<int> Sources,
        List<string> Metrics,
        string Units, List<int> Destinations);

    public record RoutesData(List<List<double>> Durations, List<List<double>> Distances);

    public async Task<RoutesData?> GetRoutes(List<List<decimal>> locations)
    {
        var uri = QueryHelpers.AddQueryString("v2/matrix/driving-car", new Dictionary<string, string?> { });
        var request = new HttpRequestMessage(HttpMethod.Post, uri);
        var query = JsonSerializer.Serialize(new FetchMatrixQuery(locations, [0],
            ["distance", "duration"], "km", Enumerable.Range(1, locations.Count - 1).ToList()), new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        request.Content = new StringContent(query, Encoding.UTF8, "application/json");
        request.Headers.TryAddWithoutValidation("Authorization", apiKey);
        var response = await httpClient.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<RoutesData>();
        }
        Console.WriteLine("Could not get fetch matrix");
        return null;
    }
}