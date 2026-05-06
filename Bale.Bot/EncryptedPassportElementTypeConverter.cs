namespace Bale.Bot
{
    using System;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    internal partial class EncryptedPassportElementTypeConverter : JsonConverter<EncryptedPassportElementType>
    {
        public override void WriteJson(JsonWriter writer, EncryptedPassportElementType value, JsonSerializer serializer)
        {
            switch (value)
            {
                case EncryptedPassportElementType.PersonalDetails:
                    writer.WriteValue("personal_details");
                    break;
                case EncryptedPassportElementType.Passport:
                    writer.WriteValue("passport");
                    break;
                case EncryptedPassportElementType.DriverLicence:
                    writer.WriteValue("driver_licence");
                    break;
                case EncryptedPassportElementType.IdentityCard:
                    writer.WriteValue("identity_card");
                    break;
                case EncryptedPassportElementType.InternalPassport:
                    writer.WriteValue("internal_passport");
                    break;
                case EncryptedPassportElementType.Address:
                    writer.WriteValue("address");
                    break;
                case EncryptedPassportElementType.UtilityBill:
                    writer.WriteValue("utility_bill");
                    break;
                case EncryptedPassportElementType.BankStatement:
                    writer.WriteValue("bank_statement");
                    break;
                case EncryptedPassportElementType.RentalAgreement:
                    writer.WriteValue("rental_agreement");
                    break;
                case EncryptedPassportElementType.PassportRegistration:
                    writer.WriteValue("passport_registration");
                    break;
                case EncryptedPassportElementType.TemporaryRegistration:
                    writer.WriteValue("temporary_registration");
                    break;
                case EncryptedPassportElementType.PhoneNumber:
                    writer.WriteValue("phone_number");
                    break;
                case EncryptedPassportElementType.Email:
                    writer.WriteValue("email");
                    break;
                case (EncryptedPassportElementType)0:
                    writer.WriteValue("unknown");
                    break;
                default:
                    throw new NotSupportedException();
            }
        }

        public override EncryptedPassportElementType ReadJson(
            JsonReader reader,
            Type objectType,
            EncryptedPassportElementType existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            var token = JToken.ReadFrom(reader);
            var value = token.Value<string>();

            switch (value)
            {
                case "personal_details":
                    return EncryptedPassportElementType.PersonalDetails;
                case "passport":
                    return EncryptedPassportElementType.Passport;
                case "driver_licence":
                    return EncryptedPassportElementType.DriverLicence;
                case "identity_card":
                    return EncryptedPassportElementType.IdentityCard;
                case "internal_passport":
                    return EncryptedPassportElementType.InternalPassport;
                case "address":
                    return EncryptedPassportElementType.Address;
                case "utility_bill":
                    return EncryptedPassportElementType.UtilityBill;
                case "bank_statement":
                    return EncryptedPassportElementType.BankStatement;
                case "rental_agreement":
                    return EncryptedPassportElementType.RentalAgreement;
                case "passport_registration":
                    return EncryptedPassportElementType.PassportRegistration;
                case "temporary_registration":
                    return EncryptedPassportElementType.TemporaryRegistration;
                case "phone_number":
                    return EncryptedPassportElementType.PhoneNumber;
                case "email":
                    return EncryptedPassportElementType.Email;
                default:
                    return (EncryptedPassportElementType)0;
            }
        }
    }
}