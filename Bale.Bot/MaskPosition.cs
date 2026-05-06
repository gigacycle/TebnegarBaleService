using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class MaskPosition
    {
        //
        // Summary:
        //     The part of the face relative to which the mask should be placed.
        [JsonProperty(Required = Required.Always)]
        public MaskPositionPoint Point { get; set; }

        //
        // Summary:
        //     Shift by X-axis measured in widths of the mask scaled to the face size, from
        //     left to right. For example, choosing -1.0 will place mask just to the left of
        //     the default mask position.
        [JsonProperty(Required = Required.Always)]
        public float XShift { get; set; }

        //
        // Summary:
        //     Shift by Y-axis measured in heights of the mask scaled to the face size, from
        //     top to bottom. For example, 1.0 will place the mask just below the default mask
        //     position.
        [JsonProperty(Required = Required.Always)]
        public float YShift { get; set; }

        //
        // Summary:
        //     Mask scaling coefficient. For example, 2.0 means double size.
        [JsonProperty(Required = Required.Always)]
        public float Scale { get; set; }
    }
}