using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    [JsonConverter(typeof(ChatMemberConverter))]
    public abstract class ChatMember
    {
        //
        // Summary:
        //     The member's status in the chat.
        [JsonProperty]
        public abstract ChatMemberStatus Status { get; }

        //
        // Summary:
        //     Information about the user
        [JsonProperty(Required = Required.Always)]
        public User User { get; set; }
    }
}