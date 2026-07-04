using System.Text.Json.Serialization;

namespace Jathagam.Infrastructure.Geocoding.Models;

public class OpenCageResponse
{
    [JsonPropertyName("results")]
    public List<OpenCageResult> Results { get; set; } = [];

    [JsonPropertyName("status")]
    public OpenCageStatus Status { get; set; } = new();
}

public class OpenCageResult
{
    [JsonPropertyName("formatted")]
    public string Formatted { get; set; } = string.Empty;

    [JsonPropertyName("geometry")]
    public OpenCageGeometry Geometry { get; set; } = new();

    [JsonPropertyName("components")]
    public OpenCageComponents Components { get; set; } = new();

    [JsonPropertyName("annotations")]
    public OpenCageAnnotations Annotations { get; set; } = new();
}

public class OpenCageGeometry
{
    [JsonPropertyName("lat")]
    public decimal Lat { get; set; }

    [JsonPropertyName("lng")]
    public decimal Lng { get; set; }
}

public class OpenCageComponents
{
    [JsonPropertyName("country_code")]
    public string CountryCode { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public string State { get; set; } = string.Empty;

    [JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;

    [JsonPropertyName("town")]
    public string Town { get; set; } = string.Empty;

    [JsonPropertyName("village")]
    public string Village { get; set; } = string.Empty;

    [JsonPropertyName("county")]
    public string County { get; set; } = string.Empty;
}

public class OpenCageAnnotations
{
    [JsonPropertyName("timezone")]
    public OpenCageTimezone Timezone { get; set; } = new();
}

public class OpenCageTimezone
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class OpenCageStatus
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}
