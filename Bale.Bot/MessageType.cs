using Newtonsoft.Json;

namespace Bale.Bot
{
    [JsonConverter(typeof(MessageTypeConverter))]
    public enum MessageType
    {
        //
        // Summary:
        //     The Telegram.Bot.Types.Message is unknown
        Unknown,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains text
        Text,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.PhotoSize
        Photo,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains an Telegram.Bot.Types.Audio
        Audio,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Video
        Video,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Voice
        Voice,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Document
        Document,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Sticker
        Sticker,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Location
        Location,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Contact
        Contact,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Venue
        Venue,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Game
        Game,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.VideoNote
        VideoNote,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Payments.Invoice
        Invoice,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Payments.SuccessfulPayment
        SuccessfulPayment,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.ConnectedWebsite
        WebsiteConnected,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.NewChatMembers
        ChatMembersAdded,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.LeftChatMember
        ChatMemberLeft,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.NewChatTitle
        ChatTitleChanged,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.NewChatPhoto
        ChatPhotoChanged,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.PinnedMessage
        MessagePinned,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.DeleteChatPhoto
        ChatPhotoDeleted,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.GroupChatCreated
        GroupCreated,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.SupergroupChatCreated
        SupergroupCreated,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains a Telegram.Bot.Types.Message.ChannelChatCreated
        ChannelCreated,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains non-default Telegram.Bot.Types.Message.MigrateFromChatId
        MigratedToSupergroup,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains non-default Telegram.Bot.Types.Message.MigrateToChatId
        MigratedFromGroup,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.Poll
        Poll,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.Dice
        Dice,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.MessageAutoDeleteTimerChanged
        MessageAutoDeleteTimerChanged,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.ProximityAlertTriggered
        ProximityAlertTriggered,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.WebAppData
        WebAppData,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.VideoChatScheduled
        VideoChatScheduled,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.VideoChatStarted
        VideoChatStarted,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.VideoChatEnded
        VideoChatEnded,
        //
        // Summary:
        //     The Telegram.Bot.Types.Message contains Telegram.Bot.Types.Message.VideoChatParticipantsInvited
        VideoChatParticipantsInvited
    }
}