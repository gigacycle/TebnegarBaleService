using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace Bale.Bot
{
    internal partial class ChatTypeConverter : JsonConverter<ChatType>
    {
        public override void WriteJson(JsonWriter writer, ChatType value, JsonSerializer serializer)
        {
            switch (value)
            {
                case ChatType.Private:
                    writer.WriteValue("private");
                    break;
                case ChatType.Group:
                    writer.WriteValue("group");
                    break;
                case ChatType.Channel:
                    writer.WriteValue("channel");
                    break;
                case ChatType.Supergroup:
                    writer.WriteValue("supergroup");
                    break;
                case ChatType.Sender:
                    writer.WriteValue("sender");
                    break;
                case (ChatType)0:
                    writer.WriteValue("unknown");
                    break;
                default:
                    throw new NotSupportedException();
            }
        }

        public override ChatType ReadJson(
            JsonReader reader,
            Type objectType,
            ChatType existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            var token = JToken.ReadFrom(reader);
            var value = token.Value<string>();

            switch (value)
            {
                case "private":
                    return ChatType.Private;
                case "group":
                    return ChatType.Group;
                case "channel":
                    return ChatType.Channel;
                case "supergroup":
                    return ChatType.Supergroup;
                case "sender":
                    return ChatType.Sender;
                default:
                    return (ChatType)0;
            }
        }
    }
}
