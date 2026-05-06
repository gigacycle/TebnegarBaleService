namespace Bale.Bot
{
    using System;
    using System.Reflection;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    internal class ChatMemberConverter : JsonConverter
    {
        private static readonly TypeInfo BaseType = typeof(ChatMember).GetTypeInfo();

        public override bool CanWrite => false;

        public override bool CanRead => true;

        public override bool CanConvert(Type objectType)
        {
            return BaseType.IsAssignableFrom(objectType.GetTypeInfo());
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            JObject.FromObject(value).WriteTo(writer);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject jObject = JObject.Load(reader);
            JToken statusToken = jObject["status"];
            if (statusToken == null)
            {
                throw new JsonSerializationException("Missing status property in ChatMember JSON.");
            }

            ChatMemberStatus status = statusToken.ToObject<ChatMemberStatus>();
            Type type;

            switch (status)
            {
                case ChatMemberStatus.Creator:
                    type = typeof(ChatMemberOwner);
                    break;
                case ChatMemberStatus.Administrator:
                    type = typeof(ChatMemberAdministrator);
                    break;
                case ChatMemberStatus.Member:
                    type = typeof(ChatMemberMember);
                    break;
                case ChatMemberStatus.Left:
                    type = typeof(ChatMemberLeft);
                    break;
                case ChatMemberStatus.Kicked:
                    type = typeof(ChatMemberBanned);
                    break;
                case ChatMemberStatus.Restricted:
                    type = typeof(ChatMemberRestricted);
                    break;
                default:
                    throw new JsonSerializationException(
                        string.Format("Unknown chat member status value of '{0}'", statusToken)
                    );
            }

            jObject.Remove("status");
            object obj = Activator.CreateInstance(type);
            serializer.Populate(jObject.CreateReader(), obj);
            return obj;
        }
    }
}