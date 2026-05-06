using Newtonsoft.Json;

namespace Bale.Bot
{
    [JsonConverter(typeof(MessageEntityTypeConverter))]
    public enum MessageEntityType
    {
        //
        // Summary:
        //     A mentioned Telegram.Bot.Types.User
        Mention = 1,
        //
        // Summary:
        //     A searchable Hashtag
        Hashtag,
        //
        // Summary:
        //     A Bot command
        BotCommand,
        //
        // Summary:
        //     An url
        Url,
        //
        // Summary:
        //     An email
        Email,
        //
        // Summary:
        //     Bold text
        Bold,
        //
        // Summary:
        //     Italic text
        Italic,
        //
        // Summary:
        //     Monowidth string
        Code,
        //
        // Summary:
        //     Monowidth block
        Pre,
        //
        // Summary:
        //     Clickable text urls
        TextLink,
        //
        // Summary:
        //     Mentions for a Telegram.Bot.Types.User without Telegram.Bot.Types.User.Username
        TextMention,
        //
        // Summary:
        //     Phone number
        PhoneNumber,
        //
        // Summary:
        //     A cashtag (e.g. $EUR, $USD) - $ followed by the short currency code
        Cashtag,
        //
        // Summary:
        //     Underlined text
        Underline,
        //
        // Summary:
        //     Strikethrough text
        Strikethrough,
        //
        // Summary:
        //     Spoiler message
        Spoiler
    }
}