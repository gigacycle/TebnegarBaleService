using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Venue
    {
        //
        // Summary:
        //     Venue location
        [JsonProperty(Required = Required.Always)]
        public Location Location { get; set; }

        //
        // Summary:
        //     Name of the venue
        [JsonProperty(Required = Required.Always)]
        public string Title { get; set; }

        //
        // Summary:
        //     Address of the venue
        [JsonProperty(Required = Required.Always)]
        public string Address { get; set; }

        //
        // Summary:
        //     Optional. Foursquare identifier of the venue
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string FoursquareId { get; set; }

        //
        // Summary:
        //     Optional. Foursquare type of the venue. (For example, "arts_entertainment/default",
        //     "arts_entertainment/aquarium" or "food/icecream".)
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string FoursquareType { get; set; }

        //
        // Summary:
        //     Optional. Google Places identifier of the venue
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string GooglePlaceId { get; set; }

        //
        // Summary:
        //     Optional. Google Places type of the venue. (See supported types.)
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string GooglePlaceType { get; set; }
    }
}