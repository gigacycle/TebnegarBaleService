using Newtonsoft.Json;

namespace Bale.Bot
{
    [JsonConverter(typeof(ChatMemberStatusConverter))]
    public enum ChatMemberStatus
    {
        //
        // Summary:
        //     Creator of the Telegram.Bot.Types.Chat
        Creator = 1,
        //
        // Summary:
        //     Administrator of the Telegram.Bot.Types.Chat
        Administrator,
        //
        // Summary:
        //     Normal member of the Telegram.Bot.Types.Chat
        Member,
        //
        // Summary:
        //     A Telegram.Bot.Types.User who left the Telegram.Bot.Types.Chat
        Left,
        //
        // Summary:
        //     A Telegram.Bot.Types.User who was kicked from the Telegram.Bot.Types.Chat
        Kicked,
        //
        // Summary:
        //     A Telegram.Bot.Types.User who is restricted in the Telegram.Bot.Types.Chat
        Restricted
    }
}