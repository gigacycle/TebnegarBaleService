using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class CallbackQuery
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
        //     Optional. Description with the callback button that originated the query. Note
        //     that message content and message date will not be available if the message is
        //     too old
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Message Message { get; set; }

        //
        // Summary:
        //     Optional. Identifier of the message sent via the bot in inline mode, that originated
        //     the query
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string InlineMessageId { get; set; }

        //
        // Summary:
        //     Global identifier, uniquely corresponding to the chat to which the message with
        //     the callback button was sent. Useful for high scores in games.
        [JsonProperty(Required = Required.Always)]
        public string ChatInstance { get; set; }

        //
        // Summary:
        //     Optional. Data associated with the callback button.
        //
        // Remarks:
        //     Be aware that a bad client can send arbitrary data in this field.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Data { get; set; }

        //
        // Summary:
        //     Optional. Short name of a Telegram.Bot.Types.Game to be returned, serves as the
        //     unique identifier for the game.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string GameShortName { get; set; }

        //
        // Summary:
        //     Indicates if the User requests a Game
        public bool IsGameQuery => GameShortName != null;
    }
}