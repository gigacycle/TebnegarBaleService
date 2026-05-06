using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Voice : FileBase
    {
        //
        // Summary:
        //     Duration of the audio in seconds as defined by sender
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }

        //
        // Summary:
        //     Optional. MIME type of the file as defined by sender
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string MimeType { get; set; }
    }
}