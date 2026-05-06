using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Animation : FileBase
    {
        //
        // Summary:
        //     Video width as defined by sender
        [JsonProperty(Required = Required.Always)]
        public int Width { get; set; }

        //
        // Summary:
        //     Video height as defined by sender
        [JsonProperty(Required = Required.Always)]
        public int Height { get; set; }

        //
        // Summary:
        //     Duration of the video in seconds as defined by sender
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }

        //
        // Summary:
        //     Optional. Animation thumbnail as defined by sender
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PhotoSize Thumb { get; set; }

        //
        // Summary:
        //     Optional. Original animation filename as defined by sender
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string FileName { get; set; }

        //
        // Summary:
        //     Optional. MIME type of the file as defined by sender
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string MimeType { get; set; }
    }
}