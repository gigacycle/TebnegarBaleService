using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class EncryptedPassportElement
    {
        //
        // Summary:
        //     Element type. One of Telegram.Bot.Types.Passport.EncryptedPassportElementType
        [JsonProperty(Required = Required.Always)]
        public EncryptedPassportElementType Type { get; set; }

        //
        // Summary:
        //     Optional. Base64-encoded encrypted Telegram Passport element data provided by
        //     the user, available for Telegram.Bot.Types.Passport.EncryptedPassportElementType.PersonalDetails,
        //     Telegram.Bot.Types.Passport, Telegram.Bot.Types.Passport.EncryptedPassportElementType.DriverLicence,
        //     Telegram.Bot.Types.Passport.EncryptedPassportElementType.IdentityCard, Telegram.Bot.Types.Passport.EncryptedPassportElementType.InternalPassport
        //     and Telegram.Bot.Types.Passport.EncryptedPassportElementType.Address types. Can
        //     be decrypted and verified using the accompanying Telegram.Bot.Types.Passport.EncryptedCredentials.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Data { get; set; }

        //
        // Summary:
        //     Optional. User's verified phone number, available only for Telegram.Bot.Types.Passport.EncryptedPassportElement.PhoneNumber
        //     type.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string PhoneNumber { get; set; }

        //
        // Summary:
        //     Optional. User's verified email address, available only for Telegram.Bot.Types.Passport.EncryptedPassportElement.Email
        //     type.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Email { get; set; }

        //
        // Summary:
        //     Optional. Array of encrypted files with documents provided by the user, available
        //     for Telegram.Bot.Types.Passport.EncryptedPassportElementType.UtilityBill, Telegram.Bot.Types.Passport.EncryptedPassportElementType.BankStatement,
        //     Telegram.Bot.Types.Passport.EncryptedPassportElementType.RentalAgreement, Telegram.Bot.Types.Passport.EncryptedPassportElementType.PassportRegistration
        //     and Telegram.Bot.Types.Passport.EncryptedPassportElementType.TemporaryRegistration
        //     types. Files can be decrypted and verified using the accompanying Telegram.Bot.Types.Passport.EncryptedCredentials.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PassportFile[] Files { get; set; }

        //
        // Summary:
        //     Optional. Encrypted file with the front side of the document, provided by the
        //     user. Available for Telegram.Bot.Types.Passport, Telegram.Bot.Types.Passport.EncryptedPassportElementType.DriverLicence,
        //     Telegram.Bot.Types.Passport.EncryptedPassportElementType.IdentityCard and Telegram.Bot.Types.Passport.EncryptedPassportElementType.InternalPassport.
        //     The file can be decrypted and verified using the accompanying Telegram.Bot.Types.Passport.EncryptedCredentials.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PassportFile FrontSide { get; set; }

        //
        // Summary:
        //     Optional. Encrypted file with the reverse side of the document, provided by the
        //     user. Available for Telegram.Bot.Types.Passport.EncryptedPassportElementType.DriverLicence
        //     and Telegram.Bot.Types.Passport.EncryptedPassportElementType.IdentityCard. The
        //     file can be decrypted and verified using the accompanying Telegram.Bot.Types.Passport.EncryptedCredentials.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PassportFile ReverseSide { get; set; }

        //
        // Summary:
        //     Optional. Encrypted file with the selfie of the user holding a document, provided
        //     by the user; available for Telegram.Bot.Types.Passport, Telegram.Bot.Types.Passport.EncryptedPassportElementType.DriverLicence,
        //     Telegram.Bot.Types.Passport.EncryptedPassportElementType.IdentityCard and Telegram.Bot.Types.Passport.EncryptedPassportElementType.InternalPassport.
        //     The file can be decrypted and verified using the accompanying Telegram.Bot.Types.Passport.EncryptedCredentials.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PassportFile Selfie { get; set; }

        //
        // Summary:
        //     Optional. Array of encrypted files with translated versions of documents provided
        //     by the user. Available if requested for Telegram.Bot.Types.Passport, Telegram.Bot.Types.Passport.EncryptedPassportElementType.DriverLicence,
        //     Telegram.Bot.Types.Passport.EncryptedPassportElementType.IdentityCard, Telegram.Bot.Types.Passport.EncryptedPassportElementType.InternalPassport,
        //     Telegram.Bot.Types.Passport.EncryptedPassportElementType.UtilityBill, Telegram.Bot.Types.Passport.EncryptedPassportElementType.BankStatement,
        //     Telegram.Bot.Types.Passport.EncryptedPassportElementType.RentalAgreement, Telegram.Bot.Types.Passport.EncryptedPassportElementType.PassportRegistration
        //     and Telegram.Bot.Types.Passport.EncryptedPassportElementType.TemporaryRegistration
        //     types. Files can be decrypted and verified using the accompanying Telegram.Bot.Types.Passport.EncryptedCredentials.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public PassportFile[] Translation { get; set; }

        //
        // Summary:
        //     Base64-encoded element hash for using in PassportElementErrorUnspecified
        [JsonProperty(Required = Required.Always)]
        public string Hash { get; set; }
    }
}