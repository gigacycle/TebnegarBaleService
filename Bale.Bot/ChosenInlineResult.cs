using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChosenInlineResult
    {
        //
        // Summary:
        //     The unique identifier for the result that was chosen.
        [JsonProperty(Required = Required.Always)]
        public string ResultId { get; set; }

        //
        // Summary:
        //     The user that chose the result.
        [JsonProperty(Required = Required.Always)]
        public User From { get; set; }

        //
        // Summary:
        //     Optional. Sender location, only for bots that require user location
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Location Location { get; set; }

        //
        // Summary:
        //     Optional. Identifier of the sent inline message. Available only if there is an
        //     inline keyboard attached to the message. Will be also received in callback queries
        //     and can be used to edit the message.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string InlineMessageId { get; set; }

        //
        // Summary:
        //     The query that was used to obtain the result.
        [JsonProperty(Required = Required.Always)]
        public string Query { get; set; }
    }
}