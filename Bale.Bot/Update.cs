using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Update
    {
        //
        // Summary:
        //     The update's unique identifier. Update identifiers start from a certain positive
        //     number and increase sequentially. This ID becomes especially handy if you're
        //     using Webhooks, since it allows you to ignore repeated updates or to restore
        //     the correct update sequence, should they get out of order. If there are no new
        //     updates for at least a week, then identifier of the next update will be chosen
        //     randomly instead of sequentially.
        [JsonProperty("update_id", Required = Required.Always)]
        public int Id { get; set; }

        //
        // Summary:
        //     Optional. New incoming message of any kind — text, photo, sticker, etc.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Message Message { get; set; }

        //
        // Summary:
        //     Optional. New version of a message that is known to the bot and was edited
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Message EditedMessage { get; set; }

        //
        // Summary:
        //     Optional. New incoming channel post of any kind — text, photo, sticker, etc.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Message ChannelPost { get; set; }

        //
        // Summary:
        //     Optional. New version of a channel post that is known to the bot and was edited
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Message EditedChannelPost { get; set; }

        //
        // Summary:
        //     Optional. New incoming inline query
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public InlineQuery InlineQuery { get; set; }

        //
        // Summary:
        //     Optional. The result of a inline query that was chosen by a user and sent to
        //     their chat partner
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChosenInlineResult ChosenInlineResult { get; set; }

        //
        // Summary:
        //     Optional. New incoming callback query
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public CallbackQuery CallbackQuery { get; set; }

        //
        // Summary:
        //     Optional. New incoming shipping query. Only for invoices with flexible price
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ShippingQuery ShippingQuery { get; set; }

        //
        // Summary:
        //     Optional. New incoming pre-checkout query. Contains full information about checkout
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PreCheckoutQuery PreCheckoutQuery { get; set; }

        //
        // Summary:
        //     Optional. New poll state. Bots receive only updates about stopped polls and polls,
        //     which are sent by the bot
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Poll Poll { get; set; }

        //
        // Summary:
        //     Optional. A user changed their answer in a non-anonymous poll. Bots receive new
        //     votes only in polls that were sent by the bot itself.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PollAnswer PollAnswer { get; set; }

        //
        // Summary:
        //     Optional. The bot’s chat member status was updated in a chat. For private chats,
        //     this update is received only when the bot is blocked or unblocked by the user.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatMemberUpdated MyChatMember { get; set; }

        //
        // Summary:
        //     Optional. A chat member's status was updated in a chat. The bot must be an administrator
        //     in the chat and must explicitly specify “Telegram.Bot.Types.Enums.UpdateType.ChatMember”
        //     in the list of allowed_updates to receive these updates.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatMemberUpdated ChatMember { get; set; }

        //
        // Summary:
        //     Optional. A request to join the chat has been sent. The bot must have the Telegram.Bot.Types.ChatPermissions.CanInviteUsers
        //     administrator right in the chat to receive these updates.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public ChatJoinRequest ChatJoinRequest { get; set; }

        //
        // Summary:
        //     Gets the update type.
        //
        // Value:
        //     The update type.
        public UpdateType Type
        {
            get
            {
                if (this != null)
                {
                    if (Message != null)
                    {
                        return UpdateType.Message;
                    }

                    if (EditedMessage != null)
                    {
                        return UpdateType.EditedMessage;
                    }

                    if (InlineQuery != null)
                    {
                        return UpdateType.InlineQuery;
                    }

                    if (ChosenInlineResult != null)
                    {
                        return UpdateType.ChosenInlineResult;
                    }

                    if (CallbackQuery != null)
                    {
                        return UpdateType.CallbackQuery;
                    }

                    if (ChannelPost != null)
                    {
                        return UpdateType.ChannelPost;
                    }

                    if (EditedChannelPost != null)
                    {
                        return UpdateType.EditedChannelPost;
                    }

                    if (ShippingQuery != null)
                    {
                        return UpdateType.ShippingQuery;
                    }

                    if (PreCheckoutQuery != null)
                    {
                        return UpdateType.PreCheckoutQuery;
                    }

                    if (Poll != null)
                    {
                        return UpdateType.Poll;
                    }

                    if (PollAnswer != null)
                    {
                        return UpdateType.PollAnswer;
                    }

                    if (MyChatMember != null)
                    {
                        return UpdateType.MyChatMember;
                    }

                    if (ChatMember != null)
                    {
                        return UpdateType.ChatMember;
                    }

                    if (ChatJoinRequest != null)
                    {
                        return UpdateType.ChatJoinRequest;
                    }
                }

                return UpdateType.Unknown;
            }
        }
    }
}
