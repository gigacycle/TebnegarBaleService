using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Location
    {
        //
        // Summary:
        //     Longitude as defined by sender
        [JsonProperty(Required = Required.Always)]
        public double Longitude { get; set; }

        //
        // Summary:
        //     Latitude as defined by sender
        [JsonProperty(Required = Required.Always)]
        public double Latitude { get; set; }

        //
        // Summary:
        //     Optional. The radius of uncertainty for the location, measured in meters; 0-1500
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public float? HorizontalAccuracy { get; set; }

        //
        // Summary:
        //     Optional. Time relative to the message sending date, during which the location
        //     can be updated, in seconds. For active live locations only.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int? LivePeriod { get; set; }

        //
        // Summary:
        //     Optional. The direction in which user is moving, in degrees; 1-360. For active
        //     live locations only.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int? Heading { get; set; }

        //
        // Summary:
        //     Optional. Maximum distance for proximity alerts about approaching another chat
        //     member, in meters. For sent live locations only.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int? ProximityAlertRadius { get; set; }
    }
}