using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ProximityAlertTriggered
    {
        //
        // Summary:
        //     User that triggered the alert
        [JsonProperty(Required = Required.Always)]
        public User Traveler { get; set; }

        //
        // Summary:
        //     User that set the alert
        [JsonProperty(Required = Required.Always)]
        public User Watcher { get; set; }

        //
        // Summary:
        //     The distance between the users
        [JsonProperty(Required = Required.Always)]
        public int Distance { get; set; }
    }
}