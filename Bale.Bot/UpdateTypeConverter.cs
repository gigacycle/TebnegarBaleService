using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bale.Bot
{
    internal partial class UpdateTypeConverter : JsonConverter<UpdateType>
    {
        public override void WriteJson(JsonWriter writer, UpdateType value, JsonSerializer serializer)
        {
            switch (value)
            {
                case UpdateType.Unknown:
                    writer.WriteValue("unknown");
                    break;
                case UpdateType.Message:
                    writer.WriteValue("message");
                    break;
                case UpdateType.InlineQuery:
                    writer.WriteValue("inline_query");
                    break;
                case UpdateType.ChosenInlineResult:
                    writer.WriteValue("chosen_inline_result");
                    break;
                case UpdateType.CallbackQuery:
                    writer.WriteValue("callback_query");
                    break;
                case UpdateType.EditedMessage:
                    writer.WriteValue("edited_message");
                    break;
                case UpdateType.ChannelPost:
                    writer.WriteValue("channel_post");
                    break;
                case UpdateType.EditedChannelPost:
                    writer.WriteValue("edited_channel_post");
                    break;
                case UpdateType.ShippingQuery:
                    writer.WriteValue("shipping_query");
                    break;
                case UpdateType.PreCheckoutQuery:
                    writer.WriteValue("pre_checkout_query");
                    break;
                case UpdateType.Poll:
                    writer.WriteValue("poll");
                    break;
                case UpdateType.PollAnswer:
                    writer.WriteValue("poll_answer");
                    break;
                case UpdateType.MyChatMember:
                    writer.WriteValue("my_chat_member");
                    break;
                case UpdateType.ChatMember:
                    writer.WriteValue("chat_member");
                    break;
                case UpdateType.ChatJoinRequest:
                    writer.WriteValue("chat_join_request");
                    break;
                default:
                    throw new NotSupportedException();
            }
        }

        public override UpdateType ReadJson(
            JsonReader reader,
            Type objectType,
            UpdateType existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            var token = JToken.ReadFrom(reader);
            var value = token.Value<string>();

            switch (value)
            {
                case "unknown":
                    return UpdateType.Unknown;
                case "message":
                    return UpdateType.Message;
                case "inline_query":
                    return UpdateType.InlineQuery;
                case "chosen_inline_result":
                    return UpdateType.ChosenInlineResult;
                case "callback_query":
                    return UpdateType.CallbackQuery;
                case "edited_message":
                    return UpdateType.EditedMessage;
                case "channel_post":
                    return UpdateType.ChannelPost;
                case "edited_channel_post":
                    return UpdateType.EditedChannelPost;
                case "shipping_query":
                    return UpdateType.ShippingQuery;
                case "pre_checkout_query":
                    return UpdateType.PreCheckoutQuery;
                case "poll":
                    return UpdateType.Poll;
                case "poll_answer":
                    return UpdateType.PollAnswer;
                case "my_chat_member":
                    return UpdateType.MyChatMember;
                case "chat_member":
                    return UpdateType.ChatMember;
                case "chat_join_request":
                    return UpdateType.ChatJoinRequest;
                default:
                    return UpdateType.Unknown;
            }
        }
    }
}