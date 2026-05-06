using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public abstract class FileBase
    {
        //
        // Summary:
        //     Identifier for this file, which can be used to download or reuse the file
        [JsonProperty(Required = Required.Always)]
        public string FileId { get; set; }

        //
        // Summary:
        //     Unique identifier for this file, which is supposed to be the same over time and
        //     for different bots. Can't be used to download or reuse the file.
        [JsonProperty(Required = Required.Always)]
        public string FileUniqueId { get; set; }

        //
        // Summary:
        //     Optional. File size
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public long? FileSize { get; set; }
    }
}