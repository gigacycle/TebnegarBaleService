using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatJoinRequest
    {
        //
        // Summary:
        //     Chat to which the request was sent
        [JsonProperty(Required = Required.Always)]
        public Chat Chat { get; set; }

        //
        // Summary:
        //     User that sent the join request
        [JsonProperty(Required = Required.Always)]
        public User From { get; set; }

        //
        // Summary:
        //     Date the request was sent
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        public DateTime Date { get; set; }

        //
        // Summary:
        //     Optional. Bio of the user
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Bio { get; set; }

        //
        // Summary:
        //     Optional. Chat invite link that was used by the user to send the join request
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatInviteLink InviteLink { get; set; }
    }
}