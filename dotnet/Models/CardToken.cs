using Newtonsoft.Json;
using System.Collections.Generic;

namespace Cybersource.Models
{
    /// <summary>
    /// Saved card token sent by the Payment Provider Protocol 2.0.0 when useCardToken is true
    /// </summary>
    public class VtexCardTokenData
    {
        [JsonProperty("cardTokenType")]
        public string CardTokenType { get; set; }

        [JsonProperty("cardTokenValue")]
        public string CardTokenValue { get; set; }

        [JsonProperty("cardTokenHref")]
        public string CardTokenHref { get; set; }

        [JsonProperty("tokenExtraData")]
        public Dictionary<string, string> TokenExtraData { get; set; }

        [JsonProperty("useCvvForAuthorization")]
        public bool? UseCvvForAuthorization { get; set; }

        [JsonProperty("cardTokenCvv")]
        public string CardTokenCvv { get; set; }
    }

    /// <summary>
    /// Card token returned to the gateway, so VTEX stores it in the Card Token Vault
    /// </summary>
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class VtexGeneratedCardToken
    {
        [JsonProperty("cardTokenType")]
        public string CardTokenType { get; set; }

        [JsonProperty("cardTokenValue")]
        public string CardTokenValue { get; set; }

        [JsonProperty("cardTokenExpiryMonth")]
        public string CardTokenExpiryMonth { get; set; }

        [JsonProperty("cardTokenExpiryYear")]
        public string CardTokenExpiryYear { get; set; }

        [JsonProperty("tokenExtraData")]
        public Dictionary<string, string> TokenExtraData { get; set; }

        [JsonProperty("useCvvForAuthorization")]
        public bool UseCvvForAuthorization { get; set; }
    }

    /// <summary>
    /// Cybersource TMS token used to authorize a saved card
    /// </summary>
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class PaymentInstrument
    {
        [JsonProperty("id")]
        public string id { get; set; }
    }

    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class PaymentAuthorizationOptions
    {
        public Initiator initiator { get; set; }
    }

    /// <summary>
    /// Stored credential flags: a customer-initiated payment that saves the card, or one that uses a saved card
    /// </summary>
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class Initiator
    {
        public string type { get; set; }

        public bool? credentialStoredOnFile { get; set; }

        public bool? storedCredentialUsed { get; set; }
    }

    /// <summary>
    /// Tokens Cybersource created for a payment sent with actionList TOKEN_CREATE
    /// </summary>
    public class CybersourceTokenInformation
    {
        [JsonProperty("instrumentIdentifierNew")]
        public bool? InstrumentIdentifierNew { get; set; }

        [JsonProperty("customer")]
        public TokenReference Customer { get; set; }

        [JsonProperty("paymentInstrument")]
        public TokenReference PaymentInstrument { get; set; }

        [JsonProperty("instrumentIdentifier")]
        public TokenReference InstrumentIdentifier { get; set; }
    }

    public class TokenReference
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }
}
