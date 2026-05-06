using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatMemberAdministrator : ChatMember
    {
        public override ChatMemberStatus Status => ChatMemberStatus.Administrator;

        //
        // Summary:
        //     true, if the bot is allowed to edit administrator privileges of that user
        [JsonProperty(Required = Required.Always)]
        public bool CanBeEdited { get; set; }

        //
        // Summary:
        //     Custom title for this user
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string CustomTitle { get; set; }

        //
        // Summary:
        //     true, if the user's presence in the chat is hidden
        [JsonProperty(Required = Required.Always)]
        public bool IsAnonymous { get; set; }

        //
        // Summary:
        //     true, if the administrator can access the chat event log, chat statistics, message
        //     statistics in channels, see channel members, see anonymous administrators in
        //     supergroups and ignore slow mode. Implied by any other administrator privilege
        [JsonProperty(Required = Required.Always)]
        public bool CanManageChat { get; set; }

        //
        // Summary:
        //     true, if the administrator can post in the channel, channels only
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanPostMessages { get; set; }

        //
        // Summary:
        //     true, if the administrator can edit messages of other users, channels only
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanEditMessages { get; set; }

        //
        // Summary:
        //     true, if the administrator can delete messages of other users
        [JsonProperty(Required = Required.Always)]
        public bool CanDeleteMessages { get; set; }

        //
        // Summary:
        //     true, if the administrator can manage video chats
        [Obsolete("This property will be removed in the next major version, use CanManageVideoChat instead")]
        [JsonProperty(Required = Required.Always)]
        public bool CanManageVoiceChats { get; set; }

        //
        // Summary:
        //     true, if the administrator can manage video chats
        [JsonProperty(Required = Required.Always)]
        public bool CanManageVideoChats { get; set; }

        //
        // Summary:
        //     true, if the administrator can restrict, ban or unban chat members
        [JsonProperty(Required = Required.Always)]
        public bool CanRestrictMembers { get; set; }

        //
        // Summary:
        //     true, if the administrator can add new administrators with a subset of his own
        //     privileges or demote administrators that he has promoted, directly or indirectly
        //     (promoted by administrators that were appointed by the user)
        [JsonProperty(Required = Required.Always)]
        public bool CanPromoteMembers { get; set; }

        //
        // Summary:
        //     true, if the administrator can change the chat title, photo and other settings
        [JsonProperty(Required = Required.Always)]
        public bool CanChangeInfo { get; set; }

        //
        // Summary:
        //     true, if the administrator can invite new users to the chat
        [JsonProperty(Required = Required.Always)]
        public bool CanInviteUsers { get; set; }

        //
        // Summary:
        //     true, if the administrator can pin messages, supergroups only
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanPinMessages { get; set; }
    }
}