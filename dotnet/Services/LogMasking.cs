using System.Text.RegularExpressions;

namespace Cybersource.Services
{
    /// <summary>
    /// Hides card secrets in JSON before it is logged: CVVs and the saved card tokens
    /// (a Cybersource TMS token can be charged with the merchant's keys).
    /// </summary>
    public static class LogMasking
    {
        private const string Masked = "***";

        // "securityCode": "123", "cardTokenCvv": "123", "cardTokenValue": "ABC", "csc": "123"
        private static readonly Regex SecretValues = new Regex(
            "(\"(?:securityCode|cardTokenCvv|cardTokenValue|csc)\"\\s*:\\s*)\"[^\"]*\"",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // "paymentInstrument": { "id": "ABC" }, "customer": { "id": "ABC" }, "instrumentIdentifier": { "id": "ABC" }
        private static readonly Regex TokenIds = new Regex(
            "(\"(?:paymentInstrument|customer|instrumentIdentifier)\"\\s*:\\s*\\{\\s*\"id\"\\s*:\\s*)\"[^\"]*\"",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static string Mask(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return json;
            }

            string masked = SecretValues.Replace(json, $"$1\"{Masked}\"");
            return TokenIds.Replace(masked, $"$1\"{Masked}\"");
        }
    }
}
