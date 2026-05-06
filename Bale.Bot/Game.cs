using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Game
    {
        //
        // Summary:
        //     Title of the game.
        [JsonProperty(Required = Required.Always)]
        public string Title { get; set; }

        //
        // Summary:
        //     Description of the game.
        [JsonProperty(Required = Required.Always)]
        public string Description { get; set; }

        //
        // Summary:
        //     Photo that will be displayed in the game message in chats.
        [JsonProperty(Required = Required.Always)]
        public PhotoSize[] Photo { get; set; }

        //
        // Summary:
        //     Optional. Brief description of the game or high scores included in the game message.
        //     Can be automatically edited to include current high scores for the game when
        //     the bot calls Telegram.Bot.Requests.SetGameScoreRequest, or manually edited using
        //     Telegram.Bot.Requests.EditMessageTextRequest. 0-4096 characters.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Text { get; set; }

        //
        // Summary:
        //     Optional. Special entities that appear in text, such as usernames, URLs, bot
        //     commands, etc.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public MessageEntity[] TextEntities { get; set; }

        //
        // Summary:
        //     Optional. Animation that will be displayed in the game message in chats. Upload
        //     via @BotFather
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Animation Animation { get; set; }
    }
}