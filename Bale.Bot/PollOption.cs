using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class PollOption
    {
        //
        // Summary:
        //     Option text, 1-100 characters
        [JsonProperty(Required = Required.Always)]
        public string Text { get; set; }

        //
        // Summary:
        //     Number of users that voted for this option
        [JsonProperty(Required = Required.Always)]
        public int VoterCount { get; set; }
    }
}