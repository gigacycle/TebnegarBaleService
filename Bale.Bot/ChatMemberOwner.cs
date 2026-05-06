using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatMemberOwner : ChatMember
    {
        public override ChatMemberStatus Status => ChatMemberStatus.Creator;

        //
        // Summary:
        //     Custom title for this user
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string CustomTitle { get; set; }

        //
        // Summary:
        //     True, if the user's presence in the chat is hidden
        [JsonProperty(Required = Required.Always)]
        public bool IsAnonymous { get; set; }
    }
}