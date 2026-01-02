using Newtonsoft.Json;

namespace SharedDataStore
{
    public class WinccoaMessage
    {
        [JsonProperty("tag")]
        public string Tag { get; set; }
        [JsonProperty("kwh")]
        public double Measure { get; set; }
        [JsonProperty("ts")]
        public string UtcTimeStamp { get; set; }
    }
}
