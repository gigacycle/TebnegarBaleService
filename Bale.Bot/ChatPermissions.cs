using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatPermissions
    {
        //
        // Summary:
        //     Optional. True, if the user is allowed to send text messages, contacts, locations
        //     and venues
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanSendMessages { get; set; }

        //
        // Summary:
        //     Optional. True, if the user is allowed to send audios, documents, photos, videos,
        //     video notes and voice notes, implies Telegram.Bot.Types.ChatPermissions.CanSendMessages
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanSendMediaMessages { get; set; }

        //
        // Summary:
        //     Optional. True, if the user is allowed to send polls, implies Telegram.Bot.Types.ChatPermissions.CanSendMessages
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanSendPolls { get; set; }

        //
        // Summary:
        //     Optional. True, if the user is allowed to send animations, games, stickers and
        //     use inline bots, implies Telegram.Bot.Types.ChatPermissions.CanSendMediaMessages
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanSendOtherMessages { get; set; }

        //
        // Summary:
        //     Optional. True, if the user is allowed to add web page previews to their messages,
        //     implies Telegram.Bot.Types.ChatPermissions.CanSendMediaMessages
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanAddWebPagePreviews { get; set; }

        //
        // Summary:
        //     Optional. True, if the user is allowed to change the chat title, photo and other
        //     settings. Ignored in public supergroups
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanChangeInfo { get; set; }

        //
        // Summary:
        //     Optional. True, if the user is allowed to invite new users to the chat
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanInviteUsers { get; set; }

        //
        // Summary:
        //     Optional. True, if the user is allowed to pin messages. Ignored in public supergroups
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanPinMessages { get; set; }
    }
}