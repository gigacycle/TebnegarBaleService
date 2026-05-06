namespace Bale.Bot
{
    using System;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    internal partial class MessageTypeConverter : JsonConverter<MessageType>
    {
        public override void WriteJson(JsonWriter writer, MessageType value, JsonSerializer serializer)
        {
            switch (value)
            {
                case MessageType.Unknown:
                    writer.WriteValue("unknown");
                    break;
                case MessageType.Text:
                    writer.WriteValue("text");
                    break;
                case MessageType.Photo:
                    writer.WriteValue("photo");
                    break;
                case MessageType.Audio:
                    writer.WriteValue("audio");
                    break;
                case MessageType.Video:
                    writer.WriteValue("video");
                    break;
                case MessageType.Voice:
                    writer.WriteValue("voice");
                    break;
                case MessageType.Document:
                    writer.WriteValue("document");
                    break;
                case MessageType.Sticker:
                    writer.WriteValue("sticker");
                    break;
                case MessageType.Location:
                    writer.WriteValue("location");
                    break;
                case MessageType.Contact:
                    writer.WriteValue("contact");
                    break;
                case MessageType.Venue:
                    writer.WriteValue("venue");
                    break;
                case MessageType.Game:
                    writer.WriteValue("game");
                    break;
                case MessageType.VideoNote:
                    writer.WriteValue("video_note");
                    break;
                case MessageType.Invoice:
                    writer.WriteValue("invoice");
                    break;
                case MessageType.SuccessfulPayment:
                    writer.WriteValue("successful_payment");
                    break;
                case MessageType.WebsiteConnected:
                    writer.WriteValue("website_connected");
                    break;
                case MessageType.ChatMembersAdded:
                    writer.WriteValue("chat_members_added");
                    break;
                case MessageType.ChatMemberLeft:
                    writer.WriteValue("chat_member_left");
                    break;
                case MessageType.ChatTitleChanged:
                    writer.WriteValue("chat_title_changed");
                    break;
                case MessageType.ChatPhotoChanged:
                    writer.WriteValue("chat_photo_changed");
                    break;
                case MessageType.MessagePinned:
                    writer.WriteValue("message_pinned");
                    break;
                case MessageType.ChatPhotoDeleted:
                    writer.WriteValue("chat_photo_deleted");
                    break;
                case MessageType.GroupCreated:
                    writer.WriteValue("group_created");
                    break;
                case MessageType.SupergroupCreated:
                    writer.WriteValue("supergroup_created");
                    break;
                case MessageType.ChannelCreated:
                    writer.WriteValue("channel_created");
                    break;
                case MessageType.MigratedToSupergroup:
                    writer.WriteValue("migrated_to_supergroup");
                    break;
                case MessageType.MigratedFromGroup:
                    writer.WriteValue("migrated_from_group");
                    break;
                case MessageType.Poll:
                    writer.WriteValue("poll");
                    break;
                case MessageType.Dice:
                    writer.WriteValue("dice");
                    break;
                case MessageType.MessageAutoDeleteTimerChanged:
                    writer.WriteValue("message_auto_delete_timer_changed");
                    break;
                case MessageType.ProximityAlertTriggered:
                    writer.WriteValue("proximity_alert_triggered");
                    break;
                case MessageType.WebAppData:
                    writer.WriteValue("web_app_data");
                    break;
                case MessageType.VideoChatScheduled:
                    writer.WriteValue("video_chat_scheduled");
                    break;
                case MessageType.VideoChatStarted:
                    writer.WriteValue("video_chat_started");
                    break;
                case MessageType.VideoChatEnded:
                    writer.WriteValue("video_chat_ended");
                    break;
                case MessageType.VideoChatParticipantsInvited:
                    writer.WriteValue("video_chat_participants_invited");
                    break;
                default:
                    throw new NotSupportedException();
            }
        }

        public override MessageType ReadJson(
            JsonReader reader,
            Type objectType,
            MessageType existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            var token = JToken.ReadFrom(reader);
            var value = token.Value<string>();

            switch (value)
            {
                case "unknown":
                    return MessageType.Unknown;
                case "text":
                    return MessageType.Text;
                case "photo":
                    return MessageType.Photo;
                case "audio":
                    return MessageType.Audio;
                case "video":
                    return MessageType.Video;
                case "voice":
                    return MessageType.Voice;
                case "document":
                    return MessageType.Document;
                case "sticker":
                    return MessageType.Sticker;
                case "location":
                    return MessageType.Location;
                case "contact":
                    return MessageType.Contact;
                case "venue":
                    return MessageType.Venue;
                case "game":
                    return MessageType.Game;
                case "video_note":
                    return MessageType.VideoNote;
                case "invoice":
                    return MessageType.Invoice;
                case "successful_payment":
                    return MessageType.SuccessfulPayment;
                case "website_connected":
                    return MessageType.WebsiteConnected;
                case "chat_members_added":
                    return MessageType.ChatMembersAdded;
                case "chat_member_left":
                    return MessageType.ChatMemberLeft;
                case "chat_title_changed":
                    return MessageType.ChatTitleChanged;
                case "chat_photo_changed":
                    return MessageType.ChatPhotoChanged;
                case "message_pinned":
                    return MessageType.MessagePinned;
                case "chat_photo_deleted":
                    return MessageType.ChatPhotoDeleted;
                case "group_created":
                    return MessageType.GroupCreated;
                case "supergroup_created":
                    return MessageType.SupergroupCreated;
                case "channel_created":
                    return MessageType.ChannelCreated;
                case "migrated_to_supergroup":
                    return MessageType.MigratedToSupergroup;
                case "migrated_from_group":
                    return MessageType.MigratedFromGroup;
                case "poll":
                    return MessageType.Poll;
                case "dice":
                    return MessageType.Dice;
                case "message_auto_delete_timer_changed":
                    return MessageType.MessageAutoDeleteTimerChanged;
                case "proximity_alert_triggered":
                    return MessageType.ProximityAlertTriggered;
                case "web_app_data":
                    return MessageType.WebAppData;
                case "video_chat_scheduled":
                    return MessageType.VideoChatScheduled;
                case "video_chat_started":
                    return MessageType.VideoChatStarted;
                case "video_chat_ended":
                    return MessageType.VideoChatEnded;
                case "video_chat_participants_invited":
                    return MessageType.VideoChatParticipantsInvited;
                default:
                    return MessageType.Unknown;
            }
        }
    }
}