using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class SuccessfulPayment
    {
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

        //
        // Summary:
        //     Bot specified invoice payload
        [JsonProperty(Required = Required.Always)]
        public string InvoicePayload { get; set; }

        //
        // Summary:
        //     Optional. Identifier of the shipping option chosen by the user
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string ShippingOptionId { get; set; }

        //
        // Summary:
        //     Optional. Order info provided by the user
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public OrderInfo OrderInfo { get; set; }

        //
        // Summary:
        //     Telegram payment identifier
        [JsonProperty(Required = Required.Always)]
        public string TelegramPaymentChargeId { get; set; }

        //
        // Summary:
        //     Provider payment identifier
        [JsonProperty(Required = Required.Always)]
        public string ProviderPaymentChargeId { get; set; }
    }
}