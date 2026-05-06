using Newtonsoft.Json;

namespace Bale.Bot
{
    [JsonConverter(typeof(MaskPositionPointConverter))]
    public enum MaskPositionPoint
    {
        //
        // Summary:
        //     The forehead
        Forehead = 1,
        //
        // Summary:
        //     The eyes
        Eyes,
        //
        // Summary:
        //     The mouth
        Mouth,
        //
        // Summary:
        //     The chin
        Chin
    }
}