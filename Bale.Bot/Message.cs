using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Message
    {
        //
        // Summary:
        //     Unique message identifier inside this chat
        [JsonProperty("message_id", Required = Required.Always)]
        public int MessageId { get; set; }

        //
        // Summary:
        //     Optional. Sender, empty for messages sent to channels
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public User From { get; set; }

        //
        // Summary:
        //     Optional. Sender of the message, sent on behalf of a chat. The channel itself
        //     for channel messages. The supergroup itself for messages from anonymous group
        //     administrators. The linked channel for messages automatically forwarded to the
        //     discussion group
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Chat SenderChat { get; set; }

        //
        // Summary:
        //     Date the message was sent
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        public DateTime Date { get; set; }

        //
        // Summary:
        //     Conversation the message belongs to
        [JsonProperty(Required = Required.Always)]
        public Chat Chat { get; set; }

        //
        // Summary:
        //     Optional. For forwarded messages, sender of the original message
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public User ForwardFrom { get; set; }

        //
        // Summary:
        //     Optional. For messages forwarded from channels or from anonymous administrators,
        //     information about the original sender chat
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Chat ForwardFromChat { get; set; }

        //
        // Summary:
        //     Optional. For messages forwarded from channels, identifier of the original message
        //     in the channel
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int ForwardFromMessageId { get; set; }

        //
        // Summary:
        //     Optional. For messages forwarded from channels, signature of the post author
        //     if present
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string ForwardSignature { get; set; }

        //
        // Summary:
        //     Optional. Sender's name for messages forwarded from users who disallow adding
        //     a link to their account in forwarded messages
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string ForwardSenderName { get; set; }

        //
        // Summary:
        //     Optional. For forwarded messages, date the original message was sent
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        public DateTime ForwardDate { get; set; }

        //
        // Summary:
        //     Optional. true, if the message is a channel post that was automatically forwarded
        //     to the connected discussion group
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool IsAutomaticForward { get; set; }

        //
        // Summary:
        //     Optional. For replies, the original message. Note that the Telegram.Bot.Types.Message
        //     object in this field will not contain further Telegram.Bot.Types.Message.ReplyToMessage
        //     fields even if it itself is a reply.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Message ReplyToMessage { get; set; }

        //
        // Summary:
        //     Optional. Bot through which the message was sent
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public User ViaBot { get; set; }

        //
        // Summary:
        //     Optional. Date the message was last edited
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        public DateTime EditDate { get; set; }

        //
        // Summary:
        //     Optional. true, if messages from the chat can't be forwarded to other chats.
        //     Returned only in Telegram.Bot.Requests.GetChatRequest.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool HasProtectedContent { get; set; }

        //
        // Summary:
        //     Optional. The unique identifier of a media message group this message belongs
        //     to
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string MediaGroupId { get; set; }

        //
        // Summary:
        //     Optional. Signature of the post author for messages in channels, or the custom
        //     title of an anonymous group administrator
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string AuthorSignature { get; set; }

        //
        // Summary:
        //     Optional. For text messages, the actual text of the message, 0-4096 characters
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Text { get; set; }

        //
        // Summary:
        //     Optional. For text messages, special entities like usernames, URLs, bot commands,
        //     etc. that appear in the text
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public MessageEntity[] Entities { get; set; }

        //
        // Summary:
        //     Gets the entity values.
        //
        // Value:
        //     The entity contents.
        public IEnumerable<string> EntityValues
        {
            get
            {
                if (Text != null)
                {
                    return Entities?.Select((MessageEntity entity) => Text.Substring(entity.Offset, entity.Length));
                }

                return null;
            }
        }

        //
        // Summary:
        //     Optional. Message is an animation, information about the animation. For backward
        //     compatibility, when this field is set, the Telegram.Bot.Types.Message.Document
        //     field will also be set
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Animation Animation { get; set; }

        //
        // Summary:
        //     Optional. Message is an audio file, information about the file
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Audio Audio { get; set; }

        //
        // Summary:
        //     Optional. Message is a general file, information about the file
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Document Document { get; set; }

        //
        // Summary:
        //     Optional. Message is a photo, available sizes of the photo
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PhotoSize[] Photo { get; set; }

        //
        // Summary:
        //     Optional. Message is a sticker, information about the sticker
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Sticker Sticker { get; set; }

        //
        // Summary:
        //     Optional. Message is a video, information about the video
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Video Video { get; set; }

        //
        // Summary:
        //     Optional. Message is a video note, information about the video message
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public VideoNote VideoNote { get; set; }

        //
        // Summary:
        //     Optional. Message is a voice message, information about the file
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Voice Voice { get; set; }

        //
        // Summary:
        //     Optional. Caption for the animation, audio, document, photo, video or voice,
        //     0-1024 characters
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Caption { get; set; }

        //
        // Summary:
        //     Optional. For messages with a caption, special entities like usernames, URLs,
        //     bot commands, etc. that appear in the caption
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public MessageEntity[] CaptionEntities { get; set; }

        //
        // Summary:
        //     Gets the caption entity values.
        //
        // Value:
        //     The caption entity contents.
        public IEnumerable<string> CaptionEntityValues
        {
            get
            {
                if (Caption != null)
                {
                    return CaptionEntities?.Select((MessageEntity entity) => Caption.Substring(entity.Offset, entity.Length));
                }

                return null;
            }
        }

        //
        // Summary:
        //     Optional. Message is a shared contact, information about the contact
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Contact Contact { get; set; }

        //
        // Summary:
        //     Optional. Message is a dice with random value
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Dice Dice { get; set; }

        //
        // Summary:
        //     Optional. Message is a game, information about the game
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Game Game { get; set; }

        //
        // Summary:
        //     Optional. Message is a native poll, information about the poll
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Poll Poll { get; set; }

        //
        // Summary:
        //     Optional. Message is a venue, information about the venue. For backward compatibility,
        //     when this field is set, the Telegram.Bot.Types.Message.Location field will also
        //     be set
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Venue Venue { get; set; }

        //
        // Summary:
        //     Optional. Message is a shared location, information about the location
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Location Location { get; set; }

        //
        // Summary:
        //     Optional. New members that were added to the group or supergroup and information
        //     about them (the bot itself may be one of these members)
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public User[] NewChatMembers { get; set; }

        //
        // Summary:
        //     Optional. A member was removed from the group, information about them (this member
        //     may be the bot itself)
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public User LeftChatMember { get; set; }

        //
        // Summary:
        //     Optional. A chat title was changed to this value
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string NewChatTitle { get; set; }

        //
        // Summary:
        //     Optional. A chat photo was change to this value
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PhotoSize[] NewChatPhoto { get; set; }

        //
        // Summary:
        //     Optional. Service message: the chat photo was deleted
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool DeleteChatPhoto { get; set; }

        //
        // Summary:
        //     Optional. Service message: the group has been created
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool GroupChatCreated { get; set; }

        //
        // Summary:
        //     Optional. Service message: the supergroup has been created. This field can't
        //     be received in a message coming through updates, because bot can't be a member
        //     of a supergroup when it is created. It can only be found in Telegram.Bot.Types.Message.ReplyToMessage
        //     if someone replies to a very first message in a directly created supergroup.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool SupergroupChatCreated { get; set; }

        //
        // Summary:
        //     Optional. Service message: the channel has been created. This field can't be
        //     received in a message coming through updates, because bot can't be a member of
        //     a channel when it is created. It can only be found in Telegram.Bot.Types.Message.ReplyToMessage
        //     if someone replies to a very first message in a channel.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool ChannelChatCreated { get; set; }

        //
        // Summary:
        //     Optional. Service message: auto-delete timer settings changed in the chat
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public MessageAutoDeleteTimerChanged MessageAutoDeleteTimerChanged { get; set; }

        //
        // Summary:
        //     Optional. The group has been migrated to a supergroup with the specified identifier
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public long MigrateToChatId { get; set; }

        //
        // Summary:
        //     Optional. The supergroup has been migrated from a group with the specified identifier
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public long MigrateFromChatId { get; set; }

        //
        // Summary:
        //     Optional. Specified message was pinned. Note that the Message object in this
        //     field will not contain further Telegram.Bot.Types.Message.ReplyToMessage fields
        //     even if it is itself a reply.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Message PinnedMessage { get; set; }

        //
        // Summary:
        //     Optional. Message is an invoice for a payment, information about the invoice
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Invoice Invoice { get; set; }

        //
        // Summary:
        //     Optional. Message is a service message about a successful payment, information
        //     about the payment
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public SuccessfulPayment SuccessfulPayment { get; set; }

        //
        // Summary:
        //     Optional. The domain name of the website on which the user has logged in
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string ConnectedWebsite { get; set; }

        //
        // Summary:
        //     Optional. Telegram Passport data
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PassportData PassportData { get; set; }

        //
        // Summary:
        //     Optional. Service message. A user in the chat triggered another user's proximity
        //     alert while sharing Live Location
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ProximityAlertTriggered ProximityAlertTriggered { get; set; }

        //
        // Summary:
        //     Optional. Service message: video chat scheduled
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public VideoChatScheduled VideoChatScheduled { get; set; }

        //
        // Summary:
        //     Optional. Service message: video chat started
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public VideoChatStarted VideoChatStarted { get; set; }

        //
        // Summary:
        //     Optional. Service message: video chat ended
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public VideoChatEnded VideoChatEnded { get; set; }

        //
        // Summary:
        //     Optional. Service message: new participants invited to a video chat
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public VideoChatParticipantsInvited VideoChatParticipantsInvited { get; set; }

        //
        // Summary:
        //     Optional. Service message: data sent by a Web App
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public WebAppData WebAppData { get; set; }

        //
        // Summary:
        //     Optional. Inline keyboard attached to the message. Telegram.Bot.Types.LoginUrl
        //     buttons are represented as ordinary url buttons.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public InlineKeyboardMarkup ReplyMarkup { get; set; }

        //
        // Summary:
        //     Gets the Telegram.Bot.Types.Enums.MessageType of the Telegram.Bot.Types.Message
        //
        //
        // Value:
        //     The Telegram.Bot.Types.Enums.MessageType of the Telegram.Bot.Types.Message
        public MessageType Type
        {
            get
            {
                if (this != null)
                {
                    if (Text == null)
                    {
                        if (Photo == null)
                        {
                            if (Audio == null)
                            {
                                if (Video == null)
                                {
                                    if (Voice == null)
                                    {
                                        if (Document == null)
                                        {
                                            if (Sticker == null)
                                            {
                                                if (Location != null)
                                                {
                                                    if (Venue == null)
                                                    {
                                                        return MessageType.Location;
                                                    }
                                                }
                                                else if (Venue == null)
                                                {
                                                    if (Contact == null)
                                                    {
                                                        if (Game == null)
                                                        {
                                                            if (VideoNote == null)
                                                            {
                                                                if (Invoice == null)
                                                                {
                                                                    if (SuccessfulPayment == null)
                                                                    {
                                                                        if (ConnectedWebsite == null)
                                                                        {
                                                                            User[] newChatMembers = NewChatMembers;
                                                                            if (newChatMembers == null || newChatMembers.Length <= 0)
                                                                            {
                                                                                if (LeftChatMember == null)
                                                                                {
                                                                                    if (NewChatTitle == null)
                                                                                    {
                                                                                        if (NewChatPhoto == null)
                                                                                        {
                                                                                            if (PinnedMessage == null)
                                                                                            {
                                                                                                if (!DeleteChatPhoto)
                                                                                                {
                                                                                                    if (!GroupChatCreated)
                                                                                                    {
                                                                                                        if (!SupergroupChatCreated)
                                                                                                        {
                                                                                                            if (!ChannelChatCreated)
                                                                                                            {
                                                                                                                if (MigrateToChatId > 0)
                                                                                                                {
                                                                                                                    if (MigrateFromChatId > 0)
                                                                                                                    {
                                                                                                                        if (Poll == null)
                                                                                                                        {
                                                                                                                            if (Dice == null)
                                                                                                                            {
                                                                                                                                if (MessageAutoDeleteTimerChanged == null)
                                                                                                                                {
                                                                                                                                    if (ProximityAlertTriggered == null)
                                                                                                                                    {
                                                                                                                                        if (VideoChatScheduled == null)
                                                                                                                                        {
                                                                                                                                            if (VideoChatStarted == null)
                                                                                                                                            {
                                                                                                                                                if (VideoChatEnded == null)
                                                                                                                                                {
                                                                                                                                                    if (VideoChatParticipantsInvited == null)
                                                                                                                                                    {
                                                                                                                                                        if (WebAppData == null)
                                                                                                                                                        {
                                                                                                                                                            goto IL_029a;
                                                                                                                                                        }

                                                                                                                                                        return MessageType.WebAppData;
                                                                                                                                                    }

                                                                                                                                                    return MessageType.VideoChatParticipantsInvited;
                                                                                                                                                }

                                                                                                                                                return MessageType.VideoChatEnded;
                                                                                                                                            }

                                                                                                                                            return MessageType.VideoChatStarted;
                                                                                                                                        }

                                                                                                                                        return MessageType.VideoChatScheduled;
                                                                                                                                    }

                                                                                                                                    return MessageType.ProximityAlertTriggered;
                                                                                                                                }

                                                                                                                                return MessageType.MessageAutoDeleteTimerChanged;
                                                                                                                            }

                                                                                                                            return MessageType.Dice;
                                                                                                                        }

                                                                                                                        return MessageType.Poll;
                                                                                                                    }

                                                                                                                    return MessageType.MigratedFromGroup;
                                                                                                                }

                                                                                                                return MessageType.MigratedToSupergroup;
                                                                                                            }

                                                                                                            return MessageType.ChannelCreated;
                                                                                                        }

                                                                                                        return MessageType.SupergroupCreated;
                                                                                                    }

                                                                                                    return MessageType.GroupCreated;
                                                                                                }

                                                                                                return MessageType.ChatPhotoDeleted;
                                                                                            }

                                                                                            return MessageType.MessagePinned;
                                                                                        }

                                                                                        return MessageType.ChatPhotoChanged;
                                                                                    }

                                                                                    return MessageType.ChatTitleChanged;
                                                                                }

                                                                                return MessageType.ChatMemberLeft;
                                                                            }

                                                                            return MessageType.ChatMembersAdded;
                                                                        }

                                                                        return MessageType.WebsiteConnected;
                                                                    }

                                                                    return MessageType.SuccessfulPayment;
                                                                }

                                                                return MessageType.Invoice;
                                                            }

                                                            return MessageType.VideoNote;
                                                        }

                                                        return MessageType.Game;
                                                    }

                                                    return MessageType.Contact;
                                                }

                                                return MessageType.Venue;
                                            }

                                            return MessageType.Sticker;
                                        }

                                        return MessageType.Document;
                                    }

                                    return MessageType.Voice;
                                }

                                return MessageType.Video;
                            }

                            return MessageType.Audio;
                        }

                        return MessageType.Photo;
                    }

                    return MessageType.Text;
                }

                goto IL_029a;
            IL_029a:
                return MessageType.Unknown;
            }
        }
    }
}
