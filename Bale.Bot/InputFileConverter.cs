using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bale.Bot
{
    internal class InputFileConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return typeof(InputFileStream).IsAssignableFrom(objectType);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            switch (((IInputFile)value).FileType)
            {
                case FileType.Stream:
                    writer.WriteValue((object)null);
                    return;
                case FileType.Id:
                    if (value is InputBaleFile inputTelegramFile)
                    {
                        writer.WriteValue(inputTelegramFile.FileId);
                        return;
                    }

                    break;
                case FileType.Url:
                    if (value is InputOnlineFile inputOnlineFile)
                    {
                        writer.WriteValue(inputOnlineFile.Url);
                        return;
                    }

                    break;
            }

            throw new NotSupportedException("File Type is not supported");
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            string text = JToken.ReadFrom(reader).Value<string>();
            if (text == null)
            {
                return new InputFileStream(Stream.Null);
            }

            if (!Uri.TryCreate(text, UriKind.Absolute, out var _))
            {
                return new InputBaleFile(text);
            }

            return new InputOnlineFile(text);
        }
    }
}