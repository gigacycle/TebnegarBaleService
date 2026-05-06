using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class VideoChatEnded
    {
        //
        // Summary:
        //     Video chat duration; in seconds
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }
    }
}