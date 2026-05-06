using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Document : FileBase
    {
        //
        // Summary:
        //     Optional. Document thumbnail as defined by sender
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public PhotoSize Thumb { get; set; }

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
    }
}