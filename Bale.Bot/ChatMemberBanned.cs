using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatMemberBanned : ChatMember
    {
        public override ChatMemberStatus Status => ChatMemberStatus.Kicked;

        //
        // Summary:
        //     Date when restrictions will be lifted for this user, UTC time
        [JsonConverter(typeof(BanTimeUnixDateTimeConverter))]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public DateTime? UntilDate { get; set; }
    }
}