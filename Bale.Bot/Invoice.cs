using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Invoice
    {
        //
        // Summary:
        //     Product name
        [JsonProperty(Required = Required.Always)]
        public string Title { get; set; }

        //
        // Summary:
        //     Product description
        [JsonProperty(Required = Required.Always)]
        public string Description { get; set; }

        //
        // Summary:
        //     Unique bot deep-linking parameter that can be used to generate this invoice
        [JsonProperty(Required = Required.Always)]
        public string StartParameter { get; set; }

        //
        // Summary:
        //     Three-letter ISO 4217 currency code
        [JsonProperty(Required = Required.Always)]
        public string Currency { get; set; }

        //
        // Summary:
        //     Total price in the smallest units of the currency (integer, not float/double).
        //
        //
        //     For example, for a price of US$ 1.45 pass amount = 145. See the exp parameter
        //     in currencies.json, it shows the number of digits past the decimal point for
        //     each currency (2 for the majority of currencies).
        [JsonProperty(Required = Required.Always)]
        public int TotalAmount { get; set; }
    }
}