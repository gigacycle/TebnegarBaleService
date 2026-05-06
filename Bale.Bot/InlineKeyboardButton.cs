using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class InlineKeyboardButton : IKeyboardButton
    {
        [JsonProperty(Required = Required.Always)]
        public string Text { get; set; }

        //
        // Summary:
        //     Optional. HTTP or tg:// url to be opened when button is pressed
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Url { get; set; }

        //
        // Summary:
        //     Optional. An HTTP URL used to automatically authorize the user. Can be used as
        //     a replacement for the Telegram Login Widget.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public LoginUrl LoginUrl { get; set; }

        //
        // Summary:
        //     Optional. Data to be sent in a callback query to the bot when button is pressed,
        //     1-64 bytes
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string CallbackData { get; set; }

        //
        // Summary:
        //     Optional. Description of the Web App that will be launched when the user presses
        //     the button. The Web App will be able to send an arbitrary message on behalf of
        //     the user using the request Telegram.Bot.Requests.AnswerWebAppQueryRequest. Available
        //     only in private chats between a user and the bot.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public WebAppInfo WebApp { get; set; }

        //
        // Summary:
        //     Optional. If set, pressing the button will prompt the user to select one of their
        //     chats, open that chat and insert the bot’s username and the specified inline
        //     query in the input field. Can be empty, in which case just the bot’s username
        //     will be inserted.
        //
        // Remarks:
        //     Note: This offers an easy way for users to start using your bot in inline mode
        //     when they are currently in a private chat with it. Especially useful when combined
        //     with SwitchPm… actions – in this case the user will be automatically returned
        //     to the chat they switched from, skipping the chat selection screen.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string SwitchInlineQuery { get; set; }

        //
        // Summary:
        //     Optional. If set, pressing the button will insert the bot’s username and the
        //     specified inline query in the current chat’s input field. Can be empty, in which
        //     case only the bot’s username will be inserted.
        //
        // Remarks:
        //     This offers a quick way for the user to open your bot in inline mode in the same
        //     chat – good for selecting something from multiple options.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string SwitchInlineQueryCurrentChat { get; set; }

        //
        // Summary:
        //     Optional. Description of the game that will be launched when the user presses
        //     the button.
        //
        // Remarks:
        //     NOTE: This type of button must always be the first button in the first row.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public CallbackGame CallbackGame { get; set; }

        //
        // Summary:
        //     Optional. Specify True, to send a Pay button.
        //
        // Remarks:
        //     NOTE: This type of button must always be the first button in the first row.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool Pay { get; set; }

        //
        // Summary:
        //     Instantiates new Inline Keyboard object
        //
        // Parameters:
        //   text:
        //     Label text on the button
        [JsonConstructor]
        public InlineKeyboardButton(string text)
        {
            Text = text;
        }

        //
        // Summary:
        //     Creates an inline keyboard button that opens a HTTP url when pressed
        //
        // Parameters:
        //   text:
        //     Label text on the button
        //
        //   url:
        //     HTTP or tg:// url to be opened when button is pressed
        public static InlineKeyboardButton WithUrl(string text, string url)
        {
            return new InlineKeyboardButton(text)
            {
                Url = url
            };
        }

        //
        // Summary:
        //     Creates an inline keyboard button that opens a HTTP url to automatically authorize
        //     the user
        //
        // Parameters:
        //   text:
        //     Label text on the button
        //
        //   loginUrl:
        //     An HTTP URL used to automatically authorize the user. Can be used as a replacement
        //     for the Telegram Login Widget.
        public static InlineKeyboardButton WithLoginUrl(string text, LoginUrl loginUrl)
        {
            return new InlineKeyboardButton(text)
            {
                LoginUrl = loginUrl
            };
        }

        //
        // Summary:
        //     Creates an inline keyboard button that sends Telegram.Bot.Types.CallbackQuery
        //     to bot when pressed
        //
        // Parameters:
        //   textAndCallbackData:
        //     Text and data of the button to be sent in a callback query to the bot when button
        //     is pressed, 1-64 bytes
        public static InlineKeyboardButton WithCallbackData(string textAndCallbackData)
        {
            return new InlineKeyboardButton(textAndCallbackData)
            {
                CallbackData = textAndCallbackData
            };
        }

        //
        // Summary:
        //     Creates an inline keyboard button that sends Telegram.Bot.Types.CallbackQuery
        //     to bot when pressed
        //
        // Parameters:
        //   text:
        //     Label text on the button
        //
        //   callbackData:
        //     Data to be sent in a callback query to the bot when button is pressed, 1-64 bytes
        public static InlineKeyboardButton WithCallbackData(string text, string callbackData)
        {
            return new InlineKeyboardButton(text)
            {
                CallbackData = callbackData
            };
        }

        //
        // Summary:
        //     Creates an inline keyboard button. Pressing the button will prompt the user to
        //     select one of their chats, open that chat and insert the bot’s username and the
        //     specified inline query in the input field.
        //
        // Parameters:
        //   text:
        //     Label text on the button
        //
        //   query:
        //     If set, pressing the button will prompt the user to select one of their chats,
        //     open that chat and insert the bot’s username and the specified inline query in
        //     the input field. Can be empty, in which case just the bot’s username will be
        //     inserted.
        public static InlineKeyboardButton WithSwitchInlineQuery(string text, string query = "")
        {
            return new InlineKeyboardButton(text)
            {
                SwitchInlineQuery = query
            };
        }

        //
        // Summary:
        //     Creates an inline keyboard button. Pressing the button will insert the bot’s
        //     username and the specified inline query in the current chat’s input field.
        //
        // Parameters:
        //   text:
        //     Label text on the button
        //
        //   query:
        //     If set, pressing the button will insert the bot’s username and the specified
        //     inline query in the current chat’s input field. Can be empty, in which case only
        //     the bot’s username will be inserted.
        public static InlineKeyboardButton WithSwitchInlineQueryCurrentChat(string text, string query = "")
        {
            return new InlineKeyboardButton(text)
            {
                SwitchInlineQueryCurrentChat = query
            };
        }

        //
        // Summary:
        //     Creates an inline keyboard button. Pressing the button will launch the game.
        //
        //
        // Parameters:
        //   text:
        //     Label text on the button
        //
        //   callbackGame:
        //     Description of the game that will be launched when the user presses the button.
        public static InlineKeyboardButton WithCallBackGame(string text, CallbackGame callbackGame = null)
        {
            return new InlineKeyboardButton(text)
            {
                CallbackGame = (callbackGame == null ? new CallbackGame() : callbackGame)
            };
        }

        //
        // Summary:
        //     Creates an inline keyboard button for a PayButton
        //
        // Parameters:
        //   text:
        //     Label text on the button
        public static InlineKeyboardButton WithPayment(string text)
        {
            return new InlineKeyboardButton(text)
            {
                Pay = true
            };
        }

        //
        // Summary:
        //     Generate an inline keyboard button to request a web app
        //
        // Parameters:
        //   text:
        //     Button's text
        //
        //   webAppInfo:
        //     Web app information
        public static InlineKeyboardButton WithWebApp(string text, WebAppInfo webAppInfo)
        {
            return new InlineKeyboardButton(text)
            {
                WebApp = webAppInfo
            };
        }

        //
        // Summary:
        //     Performs an implicit conversion from System.String to Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton
        //     with callback data
        //
        // Parameters:
        //   textAndCallbackData:
        //     Label text and callback data of the button
        //
        // Returns:
        //     The result of the conversion.
        public static implicit operator InlineKeyboardButton(string textAndCallbackData)
        {
            if (textAndCallbackData != null)
            {
                return WithCallbackData(textAndCallbackData);
            }

            return null;
        }
    }
}