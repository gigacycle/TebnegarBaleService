using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ShippingAddress
    {
        //
        // Summary:
        //     ISO 3166-1 alpha-2 country code
        [JsonProperty(Required = Required.Always)]
        public string CountryCode { get; set; }

        //
        // Summary:
        //     State, if applicable
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string State { get; set; }

        //
        // Summary:
        //     City
        [JsonProperty(Required = Required.Always)]
        public string City { get; set; }

        //
        // Summary:
        //     First line for the address
        [JsonProperty(Required = Required.Always)]
        public string StreetLine1 { get; set; }

        //
        // Summary:
        //     Second line for the address
        [JsonProperty(Required = Required.Always)]
        public string StreetLine2 { get; set; }

        //
        // Summary:
        //     Address post code
        [JsonProperty(Required = Required.Always)]
        public string PostCode { get; set; }
    }
}