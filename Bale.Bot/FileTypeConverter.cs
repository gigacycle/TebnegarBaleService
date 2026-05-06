namespace Bale.Bot
{
    using System;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    internal partial class FileTypeConverter : JsonConverter<FileType>
    {
        public override void WriteJson(JsonWriter writer, FileType value, JsonSerializer serializer)
        {
            string strValue;

            switch (value)
            {
                case FileType.Stream:
                    strValue = "stream";
                    break;
                case FileType.Id:
                    strValue = "id";
                    break;
                case FileType.Url:
                    strValue = "url";
                    break;
                case (FileType)0:
                    strValue = "unknown";
                    break;
                default:
                    throw new NotSupportedException();
            }

            writer.WriteValue(strValue);
        }

        public override FileType ReadJson(
            JsonReader reader,
            Type objectType,
            FileType existingValue,
            bool hasExistingValue,
            JsonSerializer serializer
        )
        {
            string str = JToken.ReadFrom(reader).Value<string>();

            switch (str)
            {
                case "stream":
                    return FileType.Stream;
                case "id":
                    return FileType.Id;
                case "url":
                    return FileType.Url;
                default:
                    return (FileType)0;
            }
        }
    }
}