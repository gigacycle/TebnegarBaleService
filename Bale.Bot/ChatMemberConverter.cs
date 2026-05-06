using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace Bale.Bot
{
    internal partial class ChatMemberStatusConverter : JsonConverter<ChatMemberStatus>
    {
        public override void WriteJson(JsonWriter writer, ChatMemberStatus value, JsonSerializer serializer)
        {
            switch (value)
            {
                case ChatMemberStatus.Creator:
                    writer.WriteValue("creator");
                    break;
                case ChatMemberStatus.Administrator:
                    writer.WriteValue("administrator");
                    break;
                case ChatMemberStatus.Member:
                    writer.WriteValue("member");
                    break;
                case ChatMemberStatus.Left:
                    writer.WriteValue("left");
                    break;
                case ChatMemberStatus.Kicked:
                    writer.WriteValue("kicked");
                    break;
                case ChatMemberStatus.Restricted:
                    writer.WriteValue("restricted");
                    break;
                case (ChatMemberStatus)0:
                    writer.WriteValue("unknown");
                    break;
                default:
                    throw new NotSupportedException();
            }
        }

        public override ChatMemberStatus ReadJson(
            JsonReader reader,
            Type objectType,
            ChatMemberStatus existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            var token = JToken.ReadFrom(reader);
            var value = token.Value<string>();

            switch (value)
            {
                case "creator":
                    return ChatMemberStatus.Creator;
                case "administrator":
                    return ChatMemberStatus.Administrator;
                case "member":
                    return ChatMemberStatus.Member;
                case "left":
                    return ChatMemberStatus.Left;
                case "kicked":
                    return ChatMemberStatus.Kicked;
                case "restricted":
                    return ChatMemberStatus.Restricted;
                default:
                    return (ChatMemberStatus)0;
            }
        }
    }
}