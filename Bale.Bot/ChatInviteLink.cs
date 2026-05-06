using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatInviteLink
    {
        //
        // Summary:
        //     The invite link. If the link was created by another chat administrator, then
        //     the second part of the link will be replaced with “…”.
        [JsonProperty(Required = Required.Always)]
        public string InviteLink { get; set; }

        //
        // Summary:
        //     Creator of the link
        [JsonProperty(Required = Required.Always)]
        public User Creator { get; set; }

        //
        // Summary:
        //     true, if users joining the chat via the link need to be approved by chat administrators
        [JsonProperty(Required = Required.Always)]
        public bool CreatesJoinRequest { get; set; }

        //
        // Summary:
        //     true, if the link is primary
        [JsonProperty(Required = Required.Always)]
        public bool IsPrimary { get; set; }

        //
        // Summary:
        //     true, if the link is revoked
        [JsonProperty(Required = Required.Always)]
        public bool IsRevoked { get; set; }

        //
        // Summary:
        //     Optional. Invite link name
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Name { get; set; }

        //
        // Summary:
        //     Optional. Point in time when the link will expire or has been expired
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public DateTime ExpireDate { get; set; }

        //
        // Summary:
        //     Optional. Maximum number of users that can be members of the chat simultaneously
        //     after joining the chat via this invite link; 1-99999
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int MemberLimit { get; set; }

        //
        // Summary:
        //     Optional. Number of pending join requests created using this link
        public int PendingJoinRequestCount { get; set; }
    }
}