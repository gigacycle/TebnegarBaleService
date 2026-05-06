using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class LoginUrl
    {
        //
        // Summary:
        //     An HTTP URL to be opened with user authorization data added to the query string
        //     when the button is pressed. If the user refuses to provide authorization data,
        //     the original URL without information about the user will be opened. The data
        //     added is the same as described in Receiving authorization data .
        //
        //     NOTE: You must always check the hash of the received data to verify the authentication
        //     and the integrity of the data as described in Checking authorization.
        [JsonProperty(Required = Required.Always)]
        public string Url { get; set; }

        //
        // Summary:
        //     Optional. New text of the button in forwarded messages
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string ForwardText { get; set; }

        //
        // Summary:
        //     Optional. Username of a bot, which will be used for user authorization. See Setting
        //     up a bot for more details. If not specified, the current bot’s username will
        //     be assumed. The url's domain must be the same as the domain linked with the bot.
        //     See Linking your domain to the bot for more details.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string BotUsername { get; set; }

        //
        // Summary:
        //     Optional. Pass True to request the permission for your bot to send messages to
        //     the user
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool RequestWriteAccess { get; set; }
    }
}