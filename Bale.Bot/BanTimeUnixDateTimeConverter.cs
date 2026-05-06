using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Bale.Bot
{
    internal class BanTimeUnixDateTimeConverter : UnixDateTimeConverter
    {
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            bool flag = (object)Nullable.GetUnderlyingType(objectType) == null;
            if (reader.TokenType == JsonToken.Integer)
            {
                object value = reader.Value;
                if (value is long && (long)value == 0L)
                {
                    if (!flag)
                    {
                        return null;
                    }

                    return null;
                }
            }

            return base.ReadJson(reader, objectType, existingValue, serializer);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null || value.Equals(default(DateTime)))
            {
                writer.WriteValue(0);
            }
            else
            {
                base.WriteJson(writer, value, serializer);
            }
        }
    }
}