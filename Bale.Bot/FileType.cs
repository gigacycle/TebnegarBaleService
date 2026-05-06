using Newtonsoft.Json;

namespace Bale.Bot
{
    [JsonConverter(typeof(FileTypeConverter))]
    public enum FileType
    {
        //
        // Summary:
        //     FileStream
        Stream = 1,
        //
        // Summary:
        //     FileId
        Id,
        //
        // Summary:
        //     File Url
        Url
    }
}