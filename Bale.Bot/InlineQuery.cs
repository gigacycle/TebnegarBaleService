using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class InlineQuery
    {
        //
        // Summary:
        //     Unique identifier for this query
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        //
        // Summary:
        //     Sender
        [JsonProperty(Required = Required.Always)]
        public User From { get; set; }

        //
        // Summary:
        //     Text of the query (up to 256 characters)
        [JsonProperty(Required = Required.Always)]
        public string Query { get; set; }

        //
        // Summary:
        //     Offset of the results to be returned, can be controlled by the bot
        [JsonProperty(Required = Required.Always)]
        public string Offset { get; set; }

        //
        // Summary:
        //     Optional. Type of the chat, from which the inline query was sent. Can be either
        //     Telegram.Bot.Types.Enums.ChatType.Sender for a private chat with the inline query
        //     sender, Telegram.Bot.Types.Enums.ChatType.Private, Telegram.Bot.Types.Enums.ChatType.Group,
        //     Telegram.Bot.Types.Enums.ChatType.Supergroup, or Telegram.Bot.Types.Enums.ChatType.Channel.
        //     The chat type should be always known for requests sent from official clients
        //     and most third-party clients, unless the request was sent from a secret chat
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatType ChatType { get; set; }

        //
        // Summary:
        //     Optional. Sender location, only for bots that request user location
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Location Location { get; set; }
    }
}