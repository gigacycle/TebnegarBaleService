using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatLocation
    {
        //
        // Summary:
        //     The location to which the supergroup is connected. Can't be a live location.
        [JsonProperty(Required = Required.Always)]
        public Location Location { get; set; }

        //
        // Summary:
        //     Location address; 1-64 characters, as defined by the chat owner
        [JsonProperty(Required = Required.Always)]
        public string Address { get; set; }
    }
}