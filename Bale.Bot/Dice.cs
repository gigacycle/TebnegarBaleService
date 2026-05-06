using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Dice
    {
        //
        // Summary:
        //     Emoji on which the dice throw animation is based
        [JsonProperty(Required = Required.Always)]
        public string Emoji { get; set; }

        //
        // Summary:
        //     Value of the dice, 1-6 for Bale.Bot.Types.Enums.Emoji.Dice (“🎲”), Bale.Bot.Types.Enums.Emoji.Darts
        //     (“🎯”) and Bale.Bot.Types.Enums.Emoji.Bowling ("🎳"), 1-5 for Bale.Bot.Types.Enums.Emoji.Basketball
        //     (“🏀”) and Bale.Bot.Types.Enums.Emoji.Football("⚽"), and values 1-64 for
        //     Bale.Bot.Types.Enums.Emoji.SlotMachine ("🎰"). Defaults to Bale.Bot.Types.Enums.Emoji.Dice
        //     (“🎲”)
        [JsonProperty(Required = Required.Always)]
        public int Value { get; set; }
    }
}