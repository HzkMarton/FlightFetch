using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FlightFetch.Models
{
    internal class Aircraft
    {
        [JsonPropertyName("flight")]
        public required string Callsign { get; set; }
        [JsonPropertyName("r")]
        public required string Registration { get; set; }
        [JsonPropertyName("lat")]
        public required double Latitude { get; set; }
        [JsonPropertyName("lon")]
        public required double Longitude { get; set; }
        [JsonPropertyName("alt_baro")]
        public required object Height { get; set; }
        [JsonPropertyName("baro_rate")]
        public required double Speed { get; set; }
        [JsonPropertyName("track")]
        public required double Track { get; set; }

    }
}
