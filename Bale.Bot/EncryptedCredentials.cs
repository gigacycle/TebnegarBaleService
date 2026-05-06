using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class EncryptedCredentials
    {
        //
        // Summary:
        //     Base64-encoded encrypted JSON-serialized data with unique user's payload, data
        //     hashes and secrets required for Telegram.Bot.Types.Passport.EncryptedPassportElement
        //     decryption and authentication.
        [JsonProperty(Required = Required.Always)]
        public string Data { get; set; }

        //
        // Summary:
        //     Base64-encoded data hash for data authentication.
        [JsonProperty(Required = Required.Always)]
        public string Hash { get; set; }

        //
        // Summary:
        //     Base64-encoded secret, encrypted with the bot’s public RSA key, required for
        //     data decryption.
        [JsonProperty(Required = Required.Always)]
        public string Secret { get; set; }
    }
}