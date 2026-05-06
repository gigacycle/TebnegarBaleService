using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Chat
    {
        //
        // Summary:
        //     Unique identifier for this chat. This number may have more than 32 significant
        //     bits and some programming languages may have difficulty/silent defects in interpreting
        //     it. But it has at most 52 significant bits, so a signed 64-bit integer or double-precision
        //     float type are safe for storing this identifier.
        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        //
        // Summary:
        //     Type of chat, can be either “private”, “group”, “supergroup” or “channel”
        [JsonProperty(Required = Required.Always)]
        public ChatType Type { get; set; }

        //
        // Summary:
        //     Optional. Title, for supergroups, channels and group chats
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Title { get; set; }

        //
        // Summary:
        //     Optional. Username, for private chats, supergroups and channels if available
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Username { get; set; }

        //
        // Summary:
        //     Optional. First name of the other party in a private chat
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string FirstName { get; set; }

        //
        // Summary:
        //     Optional. Last name of the other party in a private chat
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string LastName { get; set; }

        //
        // Summary:
        //     Optional. Chat photo. Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatPhoto Photo { get; set; }

        //
        // Summary:
        //     Optional. Bio of the other party in a private chat. Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Bio { get; set; }

        //
        // Summary:
        //     Optional. true, if privacy settings of the other party in the private chat allows
        //     to use tg://user?id=<user_id> links only in chats with the user. Returned only
        //     in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool HasPrivateForwards { get; set; }

        //
        // Summary:
        //     Optional. Description, for groups, supergroups and channel chats. Returned only
        //     in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Description { get; set; }

        //
        // Summary:
        //     Optional. Primary invite link, for groups, supergroups and channel chats. Returned
        //     only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string InviteLink { get; set; }

        //
        // Summary:
        //     Optional. The most recent pinned message (by sending date). Returned only in
        //     Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Message PinnedMessage { get; set; }

        //
        // Summary:
        //     Optional. Default chat member permissions, for groups and supergroups. Returned
        //     only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatPermissions Permissions { get; set; }

        //
        // Summary:
        //     Optional. For supergroups, the minimum allowed delay between consecutive messages
        //     sent by each unpriviledged user. Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int SlowModeDelay { get; set; }

        //
        // Summary:
        //     Optional. The time after which all messages sent to the chat will be automatically
        //     deleted; in seconds. Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int MessageAutoDeleteTime { get; set; }

        //
        // Summary:
        //     Optional. true, if messages from the chat can't be forwarded to other chats.
        //     Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool HasProtectedContent { get; set; }

        //
        // Summary:
        //     Optional. For supergroups, name of group sticker set. Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string StickerSetName { get; set; }

        //
        // Summary:
        //     Optional. True, if the bot can change the group sticker set. Returned only in
        //     Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool CanSetStickerSet { get; set; }

        //
        // Summary:
        //     Optional. Unique identifier for the linked chat, i.e. the discussion group identifier
        //     for a channel and vice versa; for supergroups and channel chats. This identifier
        //     may be greater than 32 bits and some programming languages may have difficulty/silent
        //     defects in interpreting it. But it is smaller than 52 bits, so a signed 64 bit
        //     integer or double-precision float type are safe for storing this identifier.
        //     Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public long LinkedChatId { get; set; }

        //
        // Summary:
        //     Optional. For supergroups, the location to which the supergroup is connected.
        //     Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatLocation Location { get; set; }
    }
}