using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class VideoNote : FileBase
    {
        //
        // Summary:
        //     Video width and height (diameter of the video message) as defined by sender
        [JsonProperty(Required = Required.Always)]
        public int Length { get; set; }

        //
        // Summary:
        //     Duration of the video in seconds as defined by sender
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }

        //
        // Summary:
        //     Optional. Video thumbnail
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PhotoSize Thumb { get; set; }
    }
}