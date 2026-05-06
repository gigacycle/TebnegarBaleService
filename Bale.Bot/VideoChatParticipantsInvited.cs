using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class VideoChatParticipantsInvited
    {
        //
        // Summary:
        //     Optional. New members that were invited to the voice chat
        [JsonProperty(Required = Required.Always)]
        public User[] Users { get; set; }
    }
}