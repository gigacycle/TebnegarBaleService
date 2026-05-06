using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChatPhoto
    {
        //
        // Summary:
        //     File identifier of small (160x160) chat photo. This FileId can be used only for
        //     photo download and only for as long as the photo is not changed.
        [JsonProperty(Required = Required.Always)]
        public string SmallFileId { get; set; }

        //
        // Summary:
        //     Unique file identifier of small (160x160) chat photo, which is supposed to be
        //     the same over time and for different bots. Can't be used to download or reuse
        //     the file.
        [JsonProperty(Required = Required.Always)]
        public string SmallFileUniqueId { get; set; }

        //
        // Summary:
        //     File identifier of big (640x640) chat photo. This FileId can be used only for
        //     photo download and only for as long as the photo is not changed.
        [JsonProperty(Required = Required.Always)]
        public string BigFileId { get; set; }

        //
        // Summary:
        //     Unique file identifier of big (640x640) chat photo, which is supposed to be the
        //     same over time and for different bots. Can't be used to download or reuse the
        //     file.
        [JsonProperty(Required = Required.Always)]
        public string BigFileUniqueId { get; set; }
    }
}