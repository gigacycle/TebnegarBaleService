using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Poll
    {
        //
        // Summary:
        //     Unique poll identifier
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        //
        // Summary:
        //     Poll question, 1-300 characters
        [JsonProperty(Required = Required.Always)]
        public string Question { get; set; }

        //
        // Summary:
        //     List of poll options
        [JsonProperty(Required = Required.Always)]
        public PollOption[] Options { get; set; }

        //
        // Summary:
        //     Total number of users that voted in the poll
        [JsonProperty(Required = Required.Always)]
        public int TotalVoterCount { get; set; }

        //
        // Summary:
        //     True, if the poll is closed
        [JsonProperty(Required = Required.Always)]
        public bool IsClosed { get; set; }

        //
        // Summary:
        //     True, if the poll is anonymous
        [JsonProperty(Required = Required.Always)]
        public bool IsAnonymous { get; set; }

        //
        // Summary:
        //     Poll type, currently can be “regular” or “quiz”
        [JsonProperty(Required = Required.Always)]
        public string Type { get; set; }

        //
        // Summary:
        //     True, if the poll allows multiple answers
        [JsonProperty(Required = Required.Always)]
        public bool AllowsMultipleAnswers { get; set; }

        //
        // Summary:
        //     Optional. 0-based identifier of the correct answer option. Available only for
        //     polls in the quiz mode, which are closed, or was sent (not forwarded) by the
        //     bot or to the private chat with the bot.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int CorrectOptionId { get; set; }

        //
        // Summary:
        //     Optional. Text that is shown when a user chooses an incorrect answer or taps
        //     on the lamp icon in a quiz-style poll, 0-200 characters
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Explanation { get; set; }

        //
        // Summary:
        //     Optional. Special entities like usernames, URLs, bot commands, etc. that appear
        //     in the Telegram.Bot.Types.Poll.Explanation
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public MessageEntity[] ExplanationEntities { get; set; }

        //
        // Summary:
        //     Optional. Amount of time in seconds the poll will be active after creation
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int OpenPeriod { get; set; }

        //
        // Summary:
        //     Optional. Point in time when the poll will be automatically closed
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        public DateTime CloseDate { get; set; }
    }
}