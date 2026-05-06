using Newtonsoft.Json;

namespace Bale.Bot
{
    [JsonConverter(typeof(UpdateTypeConverter))]
    public enum UpdateType
    {
        //
        // Summary:
        //     Update Type is unknown
        Unknown,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains a Telegram.Bot.Types.Message.
        Message,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an Telegram.Bot.Types.InlineQuery.
        InlineQuery,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains a Telegram.Bot.Types.ChosenInlineResult.
        ChosenInlineResult,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains a Telegram.Bot.Types.CallbackQuery
        CallbackQuery,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an edited Telegram.Bot.Types.Message
        EditedMessage,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains a channel post Telegram.Bot.Types.Message
        ChannelPost,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an edited channel post Telegram.Bot.Types.Message
        EditedChannelPost,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an Telegram.Bot.Types.Enums.UpdateType.ShippingQuery
        ShippingQuery,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an Telegram.Bot.Types.Enums.UpdateType.PreCheckoutQuery
        PreCheckoutQuery,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an Telegram.Bot.Types.Enums.UpdateType.Poll
        Poll,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an Telegram.Bot.Types.Enums.UpdateType.PollAnswer
        PollAnswer,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an Telegram.Bot.Types.Enums.UpdateType.MyChatMember
        MyChatMember,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an Telegram.Bot.Types.Enums.UpdateType.ChatMember
        ChatMember,
        //
        // Summary:
        //     The Telegram.Bot.Types.Update contains an Telegram.Bot.Types.Enums.UpdateType.ChatJoinRequest
        ChatJoinRequest
    }
}
