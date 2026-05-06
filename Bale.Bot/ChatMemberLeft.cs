using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatMemberLeft : ChatMember
    {
        public override ChatMemberStatus Status => ChatMemberStatus.Left;
    }
}