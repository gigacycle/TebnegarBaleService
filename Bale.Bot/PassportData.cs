using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class PassportData
    {
        //
        // Summary:
        //     Array with information about documents and other Telegram Passport elements that
        //     was shared with the bot.
        [JsonProperty(Required = Required.Always)]
        public EncryptedPassportElement[] Data { get; set; }

        //
        // Summary:
        //     Encrypted credentials required to decrypt the data.
        [JsonProperty(Required = Required.Always)]
        public EncryptedCredentials Credentials { get; set; }
    }
}