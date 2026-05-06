using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Sticker : FileBase
    {
        //
        // Summary:
        //     Sticker width
        [JsonProperty(Required = Required.Always)]
        public int Width { get; set; }

        //
        // Summary:
        //     Sticker height
        [JsonProperty(Required = Required.Always)]
        public int Height { get; set; }

        //
        // Summary:
        //     true, if the sticker is animated
        [JsonProperty(Required = Required.Always)]
        public bool IsAnimated { get; set; }

        //
        // Summary:
        //     true, if the sticker is a video sticker
        [JsonProperty(Required = Required.Always)]
        public bool IsVideo { get; set; }

        //
        // Summary:
        //     Optional. Sticker thumbnail in the .WEBP or .JPG format
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PhotoSize Thumb { get; set; }

        //
        // Summary:
        //     Optional. Emoji associated with the sticker
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Emoji { get; set; }

        //
        // Summary:
        //     Optional. Name of the sticker set to which the sticker belongs
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string SetName { get; set; }

        //
        // Summary:
        //     Optional. For mask stickers, the position where the mask should be placed
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public MaskPosition MaskPosition { get; set; }
    }
}