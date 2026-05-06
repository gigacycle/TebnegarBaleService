using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class MessageAutoDeleteTimerChanged
    {
        //
        // Summary:
        //     New auto-delete time for messages in the chat
        [JsonProperty(Required = Required.Always)]
        public int MessageAutoDeleteTime { get; set; }
    }
}