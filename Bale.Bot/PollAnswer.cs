using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class PollAnswer
    {
        //
        // Summary:
        //     Unique poll identifier
        [JsonProperty(Required = Required.Always)]
        public string PollId { get; set; }

        //
        // Summary:
        //     The user, who changed the answer to the poll
        [JsonProperty(Required = Required.Always)]
        public User User { get; set; }

        //
        // Summary:
        //     0-based identifiers of answer options, chosen by the user. May be empty if the
        //     user retracted their vote.
        [JsonProperty(Required = Required.Always)]
        public int[] OptionIds { get; set; }
    }
}