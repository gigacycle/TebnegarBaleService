using Newtonsoft.Json;

namespace Bale.Bot
{
    [JsonConverter(typeof(ChatTypeConverter))]
    public enum ChatType
    {
        //
        // Summary:
        //     Normal one to one Telegram.Bot.Types.Chat
        Private = 1,
        //
        // Summary:
        //     Normal group chat
        Group,
        //
        // Summary:
        //     A channel
        Channel,
        //
        // Summary:
        //     A supergroup
        Supergroup,
        //
        // Summary:
        //     “sender” for a private chat with the inline query sender
        Sender
    }
}