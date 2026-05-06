using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class WebAppInfo
    {
        //
        // Summary:
        //     An HTTPS URL of a Web App to be opened with additional data as specified in Initializing
        //     Web Apps
        [JsonProperty(Required = Required.Always)]
        public string Url { get; set; }
    }
}