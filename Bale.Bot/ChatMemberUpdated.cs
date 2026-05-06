using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatMemberUpdated
    {
        //
        // Summary:
        //     Chat the user belongs to
        [JsonProperty(Required = Required.Always)]
        public Chat Chat { get; set; }

        //
        // Summary:
        //     Performer of the action, which resulted in the change
        [JsonProperty(Required = Required.Always)]
        public User From { get; set; }

        //
        // Summary:
        //     Date the change was done
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [JsonProperty(Required = Required.Always)]
        public DateTime Date { get; set; }

        //
        // Summary:
        //     Previous information about the chat member
        [JsonProperty(Required = Required.Always)]
        public ChatMember OldChatMember { get; set; }

        //
        // Summary:
        //     New information about the chat member
        [JsonProperty(Required = Required.Always)]
        public ChatMember NewChatMember { get; set; }

        //
        // Summary:
        //     Optional. Chat invite link, which was used by the user to join the chat; for
        //     joining by invite link events only.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatInviteLink InviteLink { get; set; }
    }
}