using Newtonsoft.Json;

namespace Bale.Bot
{
    [JsonConverter(typeof(EncryptedPassportElementTypeConverter))]
    public enum EncryptedPassportElementType
    {
        //
        // Summary:
        //     Personal details
        PersonalDetails = 1,
        //
        // Summary:
        //     Passport
        Passport,
        //
        // Summary:
        //     Driver licence
        DriverLicence,
        //
        // Summary:
        //     Identity card
        IdentityCard,
        //
        // Summary:
        //     Internal passport
        InternalPassport,
        //
        // Summary:
        //     Address
        Address,
        //
        // Summary:
        //     Utility bill
        UtilityBill,
        //
        // Summary:
        //     Bank statement
        BankStatement,
        //
        // Summary:
        //     Rental agreement
        RentalAgreement,
        //
        // Summary:
        //     Passport registration
        PassportRegistration,
        //
        // Summary:
        //     Temporary registration
        TemporaryRegistration,
        //
        // Summary:
        //     Phone number
        PhoneNumber,
        //
        // Summary:
        //     Email
        Email
    }
}