namespace Bale.Bot
{
    using System;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    internal partial class MessageEntityTypeConverter : JsonConverter<MessageEntityType>
    {
        public override void WriteJson(JsonWriter writer, MessageEntityType value, JsonSerializer serializer)
        {
            switch (value)
            {
                case MessageEntityType.Mention:
                    writer.WriteValue("mention");
                    break;
                case MessageEntityType.Hashtag:
                    writer.WriteValue("hashtag");
                    break;
                case MessageEntityType.BotCommand:
                    writer.WriteValue("bot_command");
                    break;
                case MessageEntityType.Url:
                    writer.WriteValue("url");
                    break;
                case MessageEntityType.Email:
                    writer.WriteValue("email");
                    break;
                case MessageEntityType.Bold:
                    writer.WriteValue("bold");
                    break;
                case MessageEntityType.Italic:
                    writer.WriteValue("italic");
                    break;
                case MessageEntityType.Code:
                    writer.WriteValue("code");
                    break;
                case MessageEntityType.Pre:
                    writer.WriteValue("pre");
                    break;
                case MessageEntityType.TextLink:
                    writer.WriteValue("text_link");
                    break;
                case MessageEntityType.TextMention:
                    writer.WriteValue("text_mention");
                    break;
                case MessageEntityType.PhoneNumber:
                    writer.WriteValue("phone_number");
                    break;
                case MessageEntityType.Cashtag:
                    writer.WriteValue("cashtag");
                    break;
                case MessageEntityType.Underline:
                    writer.WriteValue("underline");
                    break;
                case MessageEntityType.Strikethrough:
                    writer.WriteValue("strikethrough");
                    break;
                case MessageEntityType.Spoiler:
                    writer.WriteValue("spoiler");
                    break;
                case (MessageEntityType)0:
                    writer.WriteValue("unknown");
                    break;
                default:
                    throw new NotSupportedException();
            }
        }

        public override MessageEntityType ReadJson(
            JsonReader reader,
            Type objectType,
            MessageEntityType existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            var token = JToken.ReadFrom(reader);
            var value = token.Value<string>();

            switch (value)
            {
                case "mention":
                    return MessageEntityType.Mention;
                case "hashtag":
                    return MessageEntityType.Hashtag;
                case "bot_command":
                    return MessageEntityType.BotCommand;
                case "url":
                    return MessageEntityType.Url;
                case "email":
                    return MessageEntityType.Email;
                case "bold":
                    return MessageEntityType.Bold;
                case "italic":
                    return MessageEntityType.Italic;
                case "code":
                    return MessageEntityType.Code;
                case "pre":
                    return MessageEntityType.Pre;
                case "text_link":
                    return MessageEntityType.TextLink;
                case "text_mention":
                    return MessageEntityType.TextMention;
                case "phone_number":
                    return MessageEntityType.PhoneNumber;
                case "cashtag":
                    return MessageEntityType.Cashtag;
                case "underline":
                    return MessageEntityType.Underline;
                case "strikethrough":
                    return MessageEntityType.Strikethrough;
                case "spoiler":
                    return MessageEntityType.Spoiler;
                default:
                    return (MessageEntityType)0;
            }
        }
    }
}