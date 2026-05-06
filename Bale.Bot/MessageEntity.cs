using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class MessageEntity
    {
        //
        // Summary:
        //     Type of the entity
        [JsonProperty(Required = Required.Always)]
        public MessageEntityType Type { get; set; }

        //
        // Summary:
        //     Offset in UTF-16 code units to the start of the entity
        [JsonProperty(Required = Required.Always)]
        public int Offset { get; set; }

        //
        // Summary:
        //     Length of the entity in UTF-16 code units
        [JsonProperty(Required = Required.Always)]
        public int Length { get; set; }

        //
        // Summary:
        //     Optional. For Telegram.Bot.Types.Enums.MessageEntityType.TextLink only, url that
        //     will be opened after user taps on the text
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Url { get; set; }

        //
        // Summary:
        //     Optional. For Telegram.Bot.Types.Enums.MessageEntityType.TextMention only, the
        //     mentioned user
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public User User { get; set; }

        //
        // Summary:
        //     Optional. For Telegram.Bot.Types.Enums.MessageEntityType.Pre only, the programming
        //     language of the entity text
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Language { get; set; }
    }
}