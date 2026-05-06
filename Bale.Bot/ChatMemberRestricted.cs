using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatMemberRestricted : ChatMember
    {
        public override ChatMemberStatus Status => ChatMemberStatus.Restricted;

        //
        // Summary:
        //     true, if the user is a member of the chat at the moment of the request
        [JsonProperty(Required = Required.Always)]
        public bool IsMember { get; set; }

        //
        // Summary:
        //     true, if the user can change the chat title, photo and other settings
        [JsonProperty(Required = Required.Always)]
        public bool CanChangeInfo { get; set; }

        //
        // Summary:
        //     true, if the user can invite new users to the chat
        [JsonProperty(Required = Required.Always)]
        public bool CanInviteUsers { get; set; }

        //
        // Summary:
        //     true, if the user can pin messages, supergroups only
        [JsonProperty(Required = Required.Always)]
        public bool CanPinMessages { get; set; }

        //
        // Summary:
        //     true, if the user can send text messages, contacts, locations and venues
        [JsonProperty(Required = Required.Always)]
        public bool CanSendMessages { get; set; }

        //
        // Summary:
        //     true, if the user can send audios, documents, photos, videos, video notes and
        //     voice notes, implies Telegram.Bot.Types.ChatMemberRestricted.CanSendMessages
        [JsonProperty(Required = Required.Always)]
        public bool CanSendMediaMessages { get; set; }

        //
        // Summary:
        //     true, if the user is allowed to send polls
        [JsonProperty(Required = Required.Always)]
        public bool CanSendPolls { get; set; }

        //
        // Summary:
        //     true, if the user can send animations, games, stickers and use inline bots, implies
        //     Telegram.Bot.Types.ChatMemberRestricted.CanSendMediaMessages
        [JsonProperty(Required = Required.Always)]
        public bool CanSendOtherMessages { get; set; }

        //
        // Summary:
        //     true, if user may add web page previews to his messages, implies Telegram.Bot.Types.ChatMemberRestricted.CanSendMediaMessages
        [JsonProperty(Required = Required.Always)]
        public bool CanAddWebPagePreviews { get; set; }

        //
        // Summary:
        //     Date when restrictions will be lifted for this user, UTC time
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        [JsonConverter(typeof(BanTimeUnixDateTimeConverter))]
        public DateTime? UntilDate { get; set; }
    }
}