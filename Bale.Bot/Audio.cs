using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Audio : FileBase
    {
        //
        // Summary:
        //     Duration of the audio in seconds as defined by sender
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }

        //
        // Summary:
        //     Optional. Performer of the audio as defined by sender or by audio tags
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Performer { get; set; }

        //
        // Summary:
        //     Optional. Title of the audio as defined by sender or by audio tags
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Title { get; set; }

        //
        // Summary:
        //     Optional. Original filename as defined by sender
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string FileName { get; set; }

        //
        // Summary:
        //     Optional. MIME type of the file as defined by sender
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string MimeType { get; set; }

        //
        // Summary:
        //     Optional. Thumbnail of the album cover to which the music file belongs
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PhotoSize Thumb { get; set; }
    }
}