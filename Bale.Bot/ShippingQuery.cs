using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ShippingQuery
    {
        //
        // Summary:
        //     Unique query identifier
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        //
        // Summary:
        //     User who sent the query
        [JsonProperty(Required = Required.Always)]
        public User From { get; set; }

        //
        // Summary:
        //     Bot specified invoice payload
        [JsonProperty(Required = Required.Always)]
        public string InvoicePayload { get; set; }

        //
        // Summary:
        //     User specified shipping address
        [JsonProperty(Required = Required.Always)]
        public ShippingAddress ShippingAddress { get; set; }
    }
}