using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FlightFetch.Models
{
    public class Aircraft
    {
        [JsonPropertyName("flight")]
        public string Callsign { get; set; }
        [JsonPropertyName("r")]
        public string? Registration { get; set; }
        [JsonPropertyName("lat")]
        public double Latitude { get; set; }
        [JsonPropertyName("lon")]
        public double Longitude { get; set; }
        [JsonPropertyName("alt_baro")]
        public object Height { get; set; }
        [JsonPropertyName("baro_rate")]
        public double Speed { get; set; }
        [JsonPropertyName("track")]
        public double Track { get; set; }

    }
}
