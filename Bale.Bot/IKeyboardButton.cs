namespace Bale.Bot
{
    public interface IKeyboardButton
    {
        //
        // Summary:
        //     Text of the button. If none of the optional fields are used, it will be sent
        //     as a message when the button is pressed
        string Text { get; set; }
    }
}