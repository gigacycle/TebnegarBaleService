using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Contact
    {
        //
        // Summary:
        //     Contact's phone number
        [JsonProperty(Required = Required.Always)]
        public string PhoneNumber { get; set; }

        //
        // Summary:
        //     Contact's first name
        [JsonProperty(Required = Required.Always)]
        public string FirstName { get; set; }

        //
        // Summary:
        //     Optional. Contact's last name
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string LastName { get; set; }

        //
        // Summary:
        //     Optional. Contact's user identifier in Telegram
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public long UserId { get; set; }

        //
        // Summary:
        //     Optional. Additional data about the contact in the form of a vCard
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Vcard { get; set; }
    }
}