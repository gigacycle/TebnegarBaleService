using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class InlineKeyboardMarkup : IReplyMarkup
    {
        //
        // Summary:
        //     Array of Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton rows, each represented
        //     by an Array of Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.
        [JsonProperty(Required = Required.Always)]
        public IEnumerable<IEnumerable<InlineKeyboardButton>> InlineKeyboard { get; }

        //
        // Summary:
        //     Initializes a new instance of the Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup
        //     class with only one keyboard button
        //
        // Parameters:
        //   inlineKeyboardButton:
        //     Keyboard button
        public InlineKeyboardMarkup(InlineKeyboardButton inlineKeyboardButton)
            : this(new InlineKeyboardButton[1] { inlineKeyboardButton })
        {
        }

        //
        // Summary:
        //     Initializes a new instance of the Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup
        //     class with a one-row keyboard
        //
        // Parameters:
        //   inlineKeyboardRow:
        //     The inline keyboard row
        public InlineKeyboardMarkup(IEnumerable<InlineKeyboardButton> inlineKeyboardRow)
            : this(new IEnumerable<InlineKeyboardButton>[1] { inlineKeyboardRow })
        {
        }

        //
        // Summary:
        //     Initializes a new instance of the Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup
        //     class.
        //
        // Parameters:
        //   inlineKeyboard:
        //     The inline keyboard.
        [JsonConstructor]
        public InlineKeyboardMarkup(IEnumerable<IEnumerable<InlineKeyboardButton>> inlineKeyboard)
        {
            InlineKeyboard = inlineKeyboard;
        }

        //
        // Summary:
        //     Generate an empty inline keyboard markup
        //
        // Returns:
        //     Empty inline keyboard markup
        public static InlineKeyboardMarkup Empty()
        {
            return new InlineKeyboardMarkup(Array.Empty<InlineKeyboardButton[]>());
        }

        //
        // Summary:
        //     Generate an inline keyboard markup with one button
        //
        // Parameters:
        //   button:
        //     Inline keyboard button
        [return: NotNullIfNotNull("button")]
        public static implicit operator InlineKeyboardMarkup(InlineKeyboardButton button)
        {
            if (button != null)
            {
                return new InlineKeyboardMarkup(button);
            }

            return null;
        }

        //
        // Summary:
        //     Generate an inline keyboard markup with one button
        //
        // Parameters:
        //   buttonText:
        //     Text of the button
        [return: NotNullIfNotNull("buttonText")]
        public static implicit operator InlineKeyboardMarkup(string buttonText)
        {
            if (buttonText != null)
            {
                return new InlineKeyboardMarkup(buttonText);
            }

            return null;
        }

        //
        // Summary:
        //     Generate an inline keyboard markup from multiple buttons
        //
        // Parameters:
        //   inlineKeyboard:
        //     Keyboard buttons
        [return: NotNullIfNotNull("inlineKeyboard")]
        public static implicit operator InlineKeyboardMarkup(IEnumerable<InlineKeyboardButton>[] inlineKeyboard)
        {
            if (inlineKeyboard != null)
            {
                return new InlineKeyboardMarkup(inlineKeyboard);
            }

            return null;
        }

        //
        // Summary:
        //     Generate an inline keyboard markup from multiple buttons on 1 row
        //
        // Parameters:
        //   inlineKeyboard:
        //     Keyboard buttons
        [return: NotNullIfNotNull("inlineKeyboard")]
        public static implicit operator InlineKeyboardMarkup(InlineKeyboardButton[] inlineKeyboard)
        {
            if (inlineKeyboard != null)
            {
                return new InlineKeyboardMarkup(inlineKeyboard);
            }

            return null;
        }
    }
}