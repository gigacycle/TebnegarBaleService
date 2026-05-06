using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class WebAppData
    {
        //
        // Summary:
        //     The data. Be aware that a bad client can send arbitrary data in this field.
        [JsonProperty(Required = Required.Always)]
        public string Data { get; set; }

        //
        // Summary:
        //     Text of the web_app keyboard button, from which the Web App was opened. Be aware
        //     that a bad client can send arbitrary data in this field.
        [JsonProperty(Required = Required.Always)]
        public string ButtonText { get; set; }
    }
}