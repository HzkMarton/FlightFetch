using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FlightFetch.Models
{
    internal class City
    {
        [JsonPropertyName("name")]
        public string? CityName { get; set; }
        [JsonPropertyName("lat")]
        public string? Latitude {  get; set; }
        [JsonPropertyName("lon")]
        public string? Longitude { get; set; }
        [JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }
    }
}
