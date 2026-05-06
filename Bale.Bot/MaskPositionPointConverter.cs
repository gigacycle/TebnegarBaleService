namespace Bale.Bot
{
    using System;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    internal partial class MaskPositionPointConverter : JsonConverter<MaskPositionPoint>
    {
        public override void WriteJson(JsonWriter writer, MaskPositionPoint value, JsonSerializer serializer)
        {
            switch (value)
            {
                case MaskPositionPoint.Forehead:
                    writer.WriteValue("forehead");
                    break;
                case MaskPositionPoint.Eyes:
                    writer.WriteValue("eyes");
                    break;
                case MaskPositionPoint.Mouth:
                    writer.WriteValue("mouth");
                    break;
                case MaskPositionPoint.Chin:
                    writer.WriteValue("chin");
                    break;
                case (MaskPositionPoint)0:
                    writer.WriteValue("unknown");
                    break;
                default:
                    throw new NotSupportedException();
            }
        }

        public override MaskPositionPoint ReadJson(
            JsonReader reader,
            Type objectType,
            MaskPositionPoint existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            var token = JToken.ReadFrom(reader);
            var value = token.Value<string>();

            switch (value)
            {
                case "forehead":
                    return MaskPositionPoint.Forehead;
                case "eyes":
                    return MaskPositionPoint.Eyes;
                case "mouth":
                    return MaskPositionPoint.Mouth;
                case "chin":
                    return MaskPositionPoint.Chin;
                default:
                    return (MaskPositionPoint)0;
            }
        }
    }
}