using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class PhotoSize : FileBase
    {
        //
        // Summary:
        //     Photo width
        [JsonProperty(Required = Required.Always)]
        public int Width { get; set; }

        //
        // Summary:
        //     Photo height
        [JsonProperty(Required = Required.Always)]
        public int Height { get; set; }
    }
}