using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class User
    {
        //
        // Summary:
        //     Unique identifier for this user or bot
        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        //
        // Summary:
        //     True, if this user is a bot
        [JsonProperty(Required = Required.Always)]
        public bool IsBot { get; set; }

        //
        // Summary:
        //     User's or bot’s first name
        [JsonProperty(Required = Required.Always)]
        public string FirstName { get; set; }

        //
        // Summary:
        //     Optional. User's or bot’s last name
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string LastName { get; set; }

        //
        // Summary:
        //     Optional. User's or bot’s username
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Username { get; set; }

        //
        // Summary:
        //     Optional. IETF language tag of the user's language
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string LanguageCode { get; set; }

        //
        // Summary:
        //     Optional. True, if the bot can be invited to groups. Returned only in Telegram.Bot.Requests.GetMeRequest
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool? CanJoinGroups { get; set; }

        //
        // Summary:
        //     Optional. True, if privacy mode is disabled for the bot. Returned only in Telegram.Bot.Requests.GetMeRequest
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool? CanReadAllGroupMessages { get; set; }

        //
        // Summary:
        //     Optional. True, if the bot supports inline queries. Returned only in Telegram.Bot.Requests.GetMeRequest
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool? SupportsInlineQueries { get; set; }

        public override string ToString()
        {
            return string.Format("{0} ({1})", (Username == null) ? (FirstName + LastName?.Insert(0, " ")) : ("@" + Username), Id);
        }
    }
}